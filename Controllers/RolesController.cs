using System.Linq;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;

namespace FinanzasPersonales.Controllers
{
    // Solo el Administrador puede entrar aquí
    [AutorizarRol("Administrador")]
    public class RolesController : Controller
    {
        private FinanzasPersonalesEntities db = new FinanzasPersonalesEntities();

        // El menú del sistema depende de estos dos nombres, por eso no se pueden borrar ni renombrar
        private bool EsRolBase(string nombre)
        {
            return nombre == "Administrador" || nombre == "Usuario";
        }

        // LISTAR
        public ActionResult Index()
        {
            return View(db.Rol.OrderBy(r => r.Nombre).ToList());
        }

        // CREAR (muestra el formulario)
        public ActionResult Create()
        {
            return View(new Rol());
        }

        // CREAR (guarda)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre,Descripcion")] Rol rol)
        {
            Validar(rol);
            if (!ModelState.IsValid) return View(rol);

            db.Rol.Add(rol);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // EDITAR (muestra el formulario)
        public ActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index");
            var rol = db.Rol.Find(id);
            if (rol == null) return HttpNotFound();
            return View(rol);
        }

        // EDITAR (guarda)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "RolId,Nombre,Descripcion")] Rol rol)
        {
            var actual = db.Rol.Find(rol.RolId);
            if (actual == null) return HttpNotFound();

            Validar(rol);
            if (EsRolBase(actual.Nombre) && rol.Nombre != actual.Nombre)
                ModelState.AddModelError("Nombre", "Los roles base del sistema no se pueden renombrar");

            if (!ModelState.IsValid) return View(rol);

            actual.Nombre = rol.Nombre;
            actual.Descripcion = rol.Descripcion;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ELIMINAR (pide confirmación)
        public ActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction("Index");
            var rol = db.Rol.Find(id);
            if (rol == null) return HttpNotFound();
            return View(rol);
        }

        // ELIMINAR (confirmado)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var rol = db.Rol.Find(id);
            if (rol == null) return RedirectToAction("Index");

            if (EsRolBase(rol.Nombre))
            {
                TempData["Error"] = "Los roles base del sistema no se pueden eliminar.";
                return RedirectToAction("Index");
            }
            if (db.Usuario.Any(u => u.RolId == id))
            {
                TempData["Error"] = "No se puede eliminar: hay usuarios con este rol.";
                return RedirectToAction("Index");
            }

            db.Rol.Remove(rol);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Reglas del formulario
        private void Validar(Rol rol)
        {
            if (string.IsNullOrWhiteSpace(rol.Nombre))
                ModelState.AddModelError("Nombre", "Escriba el nombre del rol");
            else if (rol.Nombre.Length > 50)
                ModelState.AddModelError("Nombre", "El nombre no puede pasar de 50 caracteres");
            else if (db.Rol.Any(r => r.Nombre == rol.Nombre && r.RolId != rol.RolId))
                ModelState.AddModelError("Nombre", "Ya existe un rol con ese nombre");

            if (rol.Descripcion != null && rol.Descripcion.Length > 200)
                ModelState.AddModelError("Descripcion", "La descripción no puede pasar de 200 caracteres");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
