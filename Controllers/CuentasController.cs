using System.Linq;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Controllers
{
    // Solo el rol "Usuario" maneja finanzas. Cada uno ve únicamente SUS cuentas.
    [AutorizarRol("Usuario")]
    public class CuentasController : Controller
    {
        private FinanzasPersonalesEntities db = new FinanzasPersonalesEntities();

        // Id del usuario que inició sesión
        private int UsuarioActual
        {
            get { return (int)Session["UsuarioId"]; }
        }

        // LISTAR (con el saldo actual de cada cuenta)
        public ActionResult Index()
        {
            int uid = UsuarioActual;

            // Saldo actual = saldo inicial + ingresos - gastos (LINQ)
            var lista = db.Cuenta
                .Where(c => c.UsuarioId == uid)
                .OrderBy(c => c.Nombre)
                .Select(c => new CuentaListaViewModel
                {
                    CuentaId = c.CuentaId,
                    Nombre = c.Nombre,
                    Tipo = c.Tipo,
                    SaldoInicial = c.SaldoInicial,
                    Saldo = c.SaldoInicial
                            + (c.Transaccion.Where(t => t.Tipo == "Ingreso").Sum(t => (decimal?)t.Monto) ?? 0)
                            - (c.Transaccion.Where(t => t.Tipo == "Gasto").Sum(t => (decimal?)t.Monto) ?? 0)
                })
                .ToList();

            return View(lista);
        }

        // CREAR (muestra el formulario)
        public ActionResult Create()
        {
            CargarTipos(null);
            return View(new CuentaViewModel());
        }

        // CREAR (guarda)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CuentaViewModel m)
        {
            int uid = UsuarioActual;

            if (db.Cuenta.Any(c => c.UsuarioId == uid && c.Nombre == m.Nombre))
                ModelState.AddModelError("Nombre", "Ya tiene una cuenta con ese nombre");

            if (!ModelState.IsValid)
            {
                CargarTipos(m.Tipo);
                return View(m);
            }

            db.Cuenta.Add(new Cuenta
            {
                UsuarioId = uid,
                Nombre = m.Nombre,
                Tipo = m.Tipo,
                SaldoInicial = m.SaldoInicial
            });
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // EDITAR (muestra el formulario)
        public ActionResult Edit(int? id)
        {
            int uid = UsuarioActual;
            var c = db.Cuenta.FirstOrDefault(x => x.CuentaId == id && x.UsuarioId == uid);
            if (c == null) return HttpNotFound();

            CargarTipos(c.Tipo);
            return View(new CuentaViewModel
            {
                CuentaId = c.CuentaId,
                Nombre = c.Nombre,
                Tipo = c.Tipo,
                SaldoInicial = c.SaldoInicial
            });
        }

        // EDITAR (guarda)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CuentaViewModel m)
        {
            int uid = UsuarioActual;
            var c = db.Cuenta.FirstOrDefault(x => x.CuentaId == m.CuentaId && x.UsuarioId == uid);
            if (c == null) return HttpNotFound();

            if (db.Cuenta.Any(x => x.UsuarioId == uid && x.Nombre == m.Nombre && x.CuentaId != m.CuentaId))
                ModelState.AddModelError("Nombre", "Ya tiene una cuenta con ese nombre");

            if (!ModelState.IsValid)
            {
                CargarTipos(m.Tipo);
                return View(m);
            }

            c.Nombre = m.Nombre;
            c.Tipo = m.Tipo;
            c.SaldoInicial = m.SaldoInicial;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ELIMINAR (pide confirmación)
        public ActionResult Delete(int? id)
        {
            int uid = UsuarioActual;
            var c = db.Cuenta.FirstOrDefault(x => x.CuentaId == id && x.UsuarioId == uid);
            if (c == null) return HttpNotFound();
            return View(c);
        }

        // ELIMINAR (confirmado)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int uid = UsuarioActual;
            var c = db.Cuenta.FirstOrDefault(x => x.CuentaId == id && x.UsuarioId == uid);
            if (c == null) return RedirectToAction("Index");

            if (db.Transaccion.Any(t => t.CuentaId == id))
            {
                TempData["Error"] = "No se puede eliminar: la cuenta tiene transacciones registradas.";
                return RedirectToAction("Index");
            }

            db.Cuenta.Remove(c);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Lista desplegable de tipos de cuenta
        private void CargarTipos(string seleccionado)
        {
            ViewBag.Tipos = new SelectList(new[] { "Efectivo", "Banco", "Tarjeta" }, seleccionado);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
