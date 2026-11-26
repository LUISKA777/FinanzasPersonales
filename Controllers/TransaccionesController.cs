using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Controllers
{
    // Cada usuario ve y maneja únicamente SUS transacciones
    [AutorizarRol("Usuario")]
    public class TransaccionesController : Controller
    {
        private FinanzasPersonalesEntities db = new FinanzasPersonalesEntities();

        private int UsuarioActual
        {
            get { return (int)Session["UsuarioId"]; }
        }

        // PANTALLA PRINCIPAL: filtros + lista (la lista se carga con Ajax)
        public ActionResult Index()
        {
            int uid = UsuarioActual;
            ViewBag.Cuentas = new SelectList(db.Cuenta.Where(c => c.UsuarioId == uid).OrderBy(c => c.Nombre).ToList(), "CuentaId", "Nombre");
            ViewBag.Categorias = new SelectList(db.Categoria.Where(c => c.UsuarioId == uid).OrderBy(c => c.Nombre).ToList(), "CategoriaId", "Nombre");
            return View();
        }

        // FILTRO (lo llama Ajax): busca con LINQ y devuelve solo la tabla
        public ActionResult Buscar(DateTime? desde, DateTime? hasta, int? categoriaId, int? cuentaId, string tipo)
        {
            int uid = UsuarioActual;

            // Solo transacciones de las cuentas del usuario
            var q = db.Transaccion.Where(t => t.Cuenta.UsuarioId == uid);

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
            if (categoriaId.HasValue)
            {
                int cat = categoriaId.Value;
                q = q.Where(t => t.CategoriaId == cat);
            }
            if (cuentaId.HasValue)
            {
                int cta = cuentaId.Value;
                q = q.Where(t => t.CuentaId == cta);
            }
            if (!string.IsNullOrEmpty(tipo))
            {
                q = q.Where(t => t.Tipo == tipo);
            }

            var lista = q.OrderByDescending(t => t.Fecha).ThenByDescending(t => t.TransaccionId)
                .Select(t => new TransaccionItemViewModel
                {
                    TransaccionId = t.TransaccionId,
                    Fecha = t.Fecha,
                    Cuenta = t.Cuenta.Nombre,
                    Categoria = t.Categoria.Nombre,
                    Tipo = t.Tipo,
                    Monto = t.Monto,
                    Descripcion = t.Descripcion
                }).ToList();

            return PartialView("_Lista", new ListaTransaccionesViewModel { Items = lista });
        }

        // CREAR: tipo = "Ingreso" o "Gasto"
        public ActionResult Create(string tipo)
        {
            if (tipo != "Ingreso" && tipo != "Gasto") return RedirectToAction("Index");

            CargarListas(tipo);
            return View(new TransaccionViewModel { Tipo = tipo, Fecha = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TransaccionViewModel m)
        {
            Validar(m);
            if (!ModelState.IsValid)
            {
                CargarListas(m.Tipo);
                return View(m);
            }

            db.Transaccion.Add(new Transaccion
            {
                CuentaId = m.CuentaId,
                CategoriaId = m.CategoriaId,
                Tipo = m.Tipo,
                Monto = m.Monto,
                Fecha = m.Fecha,
                Descripcion = m.Descripcion
            });
            db.SaveChanges();

            if (m.Tipo == "Gasto") RevisarPresupuesto(m.CategoriaId, m.Fecha);
            return RedirectToAction("Index");
        }

        // EDITAR
        public ActionResult Edit(int? id)
        {
            int uid = UsuarioActual;
            var t = db.Transaccion.FirstOrDefault(x => x.TransaccionId == id && x.Cuenta.UsuarioId == uid);
            if (t == null) return HttpNotFound();

            CargarListas(t.Tipo);
            return View(new TransaccionViewModel
            {
                TransaccionId = t.TransaccionId,
                CuentaId = t.CuentaId,
                CategoriaId = t.CategoriaId,
                Tipo = t.Tipo,
                Monto = t.Monto,
                Fecha = t.Fecha,
                Descripcion = t.Descripcion
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TransaccionViewModel m)
        {
            int uid = UsuarioActual;
            var t = db.Transaccion.FirstOrDefault(x => x.TransaccionId == m.TransaccionId && x.Cuenta.UsuarioId == uid);
            if (t == null) return HttpNotFound();

            // Un ingreso sigue siendo ingreso y un gasto sigue siendo gasto
            if (m.Tipo != t.Tipo)
                ModelState.AddModelError("", "No se puede cambiar el tipo de la transacción");

            Validar(m);
            if (!ModelState.IsValid)
            {
                CargarListas(t.Tipo);
                return View(m);
            }

            t.CuentaId = m.CuentaId;
            t.CategoriaId = m.CategoriaId;
            t.Monto = m.Monto;
            t.Fecha = m.Fecha;
            t.Descripcion = m.Descripcion;
            db.SaveChanges();

            if (t.Tipo == "Gasto") RevisarPresupuesto(t.CategoriaId, t.Fecha);
            return RedirectToAction("Index");
        }

        // ELIMINAR (pide confirmación)
        public ActionResult Delete(int? id)
        {
            int uid = UsuarioActual;
            var t = db.Transaccion.Include(x => x.Cuenta).Include(x => x.Categoria)
                .FirstOrDefault(x => x.TransaccionId == id && x.Cuenta.UsuarioId == uid);
            if (t == null) return HttpNotFound();
            return View(t);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int uid = UsuarioActual;
            var t = db.Transaccion.FirstOrDefault(x => x.TransaccionId == id && x.Cuenta.UsuarioId == uid);
            if (t != null)
            {
                db.Transaccion.Remove(t);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // La cuenta y la categoría deben ser del usuario, y la categoría del mismo tipo
        private void Validar(TransaccionViewModel m)
        {
            int uid = UsuarioActual;

            if (!db.Cuenta.Any(c => c.CuentaId == m.CuentaId && c.UsuarioId == uid))
                ModelState.AddModelError("CuentaId", "La cuenta no es válida");

            if (!db.Categoria.Any(c => c.CategoriaId == m.CategoriaId && c.UsuarioId == uid && c.Tipo == m.Tipo))
                ModelState.AddModelError("CategoriaId", "La categoría no es válida para este tipo");
        }

        // ALERTA DE PRESUPUESTO: si el gasto del mes pasa el límite, se avisa
        private void RevisarPresupuesto(int categoriaId, DateTime fecha)
        {
            int mes = fecha.Month;
            int anio = fecha.Year;

            var p = db.Presupuesto.FirstOrDefault(x => x.CategoriaId == categoriaId && x.Mes == mes && x.Anio == anio);
            if (p == null) return;

            DateTime inicio = new DateTime(anio, mes, 1);
            DateTime fin = inicio.AddMonths(1);

            decimal gastado = db.Transaccion
                .Where(t => t.CategoriaId == categoriaId && t.Tipo == "Gasto" && t.Fecha >= inicio && t.Fecha < fin)
                .Sum(t => (decimal?)t.Monto) ?? 0;

            if (gastado > p.MontoLimite)
            {
                string nombre = db.Categoria.Find(categoriaId).Nombre;
                TempData["Alerta"] = string.Format(
                    "¡Alerta! En la categoría \"{0}\" lleva gastado {1:N2} este mes y su presupuesto es de {2:N2}.",
                    nombre, gastado, p.MontoLimite);
            }
        }

        // Llena las listas desplegables (solo categorías del tipo indicado)
        private void CargarListas(string tipo)
        {
            int uid = UsuarioActual;
            ViewBag.Cuentas = new SelectList(db.Cuenta.Where(c => c.UsuarioId == uid).OrderBy(c => c.Nombre).ToList(), "CuentaId", "Nombre");
            ViewBag.Categorias = new SelectList(db.Categoria.Where(c => c.UsuarioId == uid && c.Tipo == tipo).OrderBy(c => c.Nombre).ToList(), "CategoriaId", "Nombre");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
