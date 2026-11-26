using System;
using System.Linq;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;

namespace FinanzasPersonales.Controllers
{
    [AutorizarRol("Usuario")]
    public class ReportesController : Controller
    {
        private FinanzasPersonalesEntities db = new FinanzasPersonalesEntities();

        private int UsuarioActual
        {
            get { return (int)Session["UsuarioId"]; }
        }

        // Pantalla con los dos gráficos (los datos se piden con Ajax)
        public ActionResult Index()
        {
            return View();
        }

        // REPORTE 1: gastos agrupados por categoría (devuelve JSON)
        public ActionResult GastosPorCategoria(DateTime? desde, DateTime? hasta)
        {
            int uid = UsuarioActual;
            var q = db.Transaccion.Where(t => t.Cuenta.UsuarioId == uid && t.Tipo == "Gasto");

            if (desde.HasValue)
            {
                DateTime d = desde.Value;
                q = q.Where(t => t.Fecha >= d);
            }
            if (hasta.HasValue)
            {
                DateTime h = hasta.Value;
                q = q.Where(t => t.Fecha <= h);
            }

            // GroupBy: suma los gastos de cada categoría
            var datos = q.GroupBy(t => t.Categoria.Nombre)
                .Select(g => new { Categoria = g.Key, Total = g.Sum(t => t.Monto) })
                .OrderByDescending(x => x.Total)
                .ToList();

            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        // REPORTE 2: ingresos contra gastos, mes por mes de un año (devuelve JSON)
        public ActionResult IngresosVsGastos(int? anio)
        {
            int uid = UsuarioActual;
            int a = (anio.HasValue && anio.Value >= 2000 && anio.Value <= 2100) ? anio.Value : DateTime.Today.Year;

            DateTime inicio = new DateTime(a, 1, 1);
            DateTime fin = inicio.AddYears(1);

            // Totales por mes y por tipo
            var totales = db.Transaccion
                .Where(t => t.Cuenta.UsuarioId == uid && t.Fecha >= inicio && t.Fecha < fin)
                .GroupBy(t => new { Mes = t.Fecha.Month, t.Tipo })
                .Select(g => new { g.Key.Mes, g.Key.Tipo, Total = g.Sum(t => t.Monto) })
                .ToList();

            // Siempre se devuelven los 12 meses (los vacíos con 0)
            var meses = Enumerable.Range(1, 12).Select(m => new
            {
                Mes = Meses.Nombre(m),
                Ingresos = totales.Where(x => x.Mes == m && x.Tipo == "Ingreso").Sum(x => x.Total),
                Gastos = totales.Where(x => x.Mes == m && x.Tipo == "Gasto").Sum(x => x.Total)
            }).ToList();

            return Json(meses, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
