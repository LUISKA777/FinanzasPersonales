using System.Linq;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Controllers
{
    // Cada usuario ve únicamente SUS categorías
    [AutorizarRol("Usuario")]
    public class CategoriasController : Controller
    {
        private FinanzasPersonalesEntities db = new FinanzasPersonalesEntities();

        private int UsuarioActual
        {
            get { return (int)Session["UsuarioId"]; }
        }

        // LISTAR
        public ActionResult Index()
        {
            int uid = UsuarioActual;
            var lista = db.Categoria
                .Where(c => c.UsuarioId == uid)
                .OrderBy(c => c.Tipo).ThenBy(c => c.Nombre)
                .ToList();
            return View(lista);
        }

        // CREAR (muestra el formulario)
        public ActionResult Create()
        {
            CargarTipos(null);
            return View(new CategoriaViewModel());
        }

        // CREAR (guarda)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CategoriaViewModel m)
        {
            int uid = UsuarioActual;

            if (db.Categoria.Any(c => c.UsuarioId == uid && c.Nombre == m.Nombre && c.Tipo == m.Tipo))
                ModelState.AddModelError("Nombre", "Ya tiene una categoría con ese nombre y tipo");

            if (!ModelState.IsValid)
            {
                CargarTipos(m.Tipo);
                return View(m);
            }

            db.Categoria.Add(new Categoria { UsuarioId = uid, Nombre = m.Nombre, Tipo = m.Tipo });
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // EDITAR (muestra el formulario)
        public ActionResult Edit(int? id)
        {
            int uid = UsuarioActual;
            var c = db.Categoria.FirstOrDefault(x => x.CategoriaId == id && x.UsuarioId == uid);
            if (c == null) return HttpNotFound();

            CargarTipos(c.Tipo);
            return View(new CategoriaViewModel { CategoriaId = c.CategoriaId, Nombre = c.Nombre, Tipo = c.Tipo });
        }

        // EDITAR (guarda)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CategoriaViewModel m)
        {
            int uid = UsuarioActual;
            var c = db.Categoria.FirstOrDefault(x => x.CategoriaId == m.CategoriaId && x.UsuarioId == uid);
            if (c == null) return HttpNotFound();

            if (db.Categoria.Any(x => x.UsuarioId == uid && x.Nombre == m.Nombre && x.Tipo == m.Tipo && x.CategoriaId != m.CategoriaId))
                ModelState.AddModelError("Nombre", "Ya tiene una categoría con ese nombre y tipo");

            // Si ya tiene movimientos o presupuestos, no se puede cambiar de Ingreso a Gasto (o al revés)
            if (c.Tipo != m.Tipo &&
                (db.Transaccion.Any(t => t.CategoriaId == m.CategoriaId) || db.Presupuesto.Any(p => p.CategoriaId == m.CategoriaId)))
                ModelState.AddModelError("Tipo", "No se puede cambiar el tipo: la categoría ya tiene movimientos o presupuestos");

            if (!ModelState.IsValid)
            {
                CargarTipos(m.Tipo);
                return View(m);
            }

            c.Nombre = m.Nombre;
            c.Tipo = m.Tipo;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ELIMINAR (pide confirmación)
        public ActionResult Delete(int? id)
        {
            int uid = UsuarioActual;
            var c = db.Categoria.FirstOrDefault(x => x.CategoriaId == id && x.UsuarioId == uid);
            if (c == null) return HttpNotFound();
            return View(c);
        }

        // ELIMINAR (confirmado)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int uid = UsuarioActual;
            var c = db.Categoria.FirstOrDefault(x => x.CategoriaId == id && x.UsuarioId == uid);
            if (c == null) return RedirectToAction("Index");

            if (db.Transaccion.Any(t => t.CategoriaId == id) || db.Presupuesto.Any(p => p.CategoriaId == id))
            {
                TempData["Error"] = "No se puede eliminar: la categoría tiene transacciones o presupuestos.";
                return RedirectToAction("Index");
            }

            db.Categoria.Remove(c);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        private void CargarTipos(string seleccionado)
        {
            ViewBag.Tipos = new SelectList(new[] { "Ingreso", "Gasto" }, seleccionado);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
