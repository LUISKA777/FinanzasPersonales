using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Controllers
{
    // Solo el Administrador puede entrar aquí
    [AutorizarRol("Administrador")]
    public class UsuariosController : Controller
    {
        private FinanzasPersonalesEntities db = new FinanzasPersonalesEntities();

        // LISTAR
        public ActionResult Index()
        {
            var lista = db.Usuario.Include(u => u.Rol).OrderBy(u => u.NombreUsuario).ToList();
            return View(lista);
        }

        // CREAR (muestra el formulario)
        public ActionResult Create()
        {
            CargarRoles(null);
            return View(new UsuarioViewModel { Activo = true });
        }

        // CREAR (guarda)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UsuarioViewModel m)
        {
            if (string.IsNullOrWhiteSpace(m.Password))
                ModelState.AddModelError("Password", "Escriba la contraseña");

            if (db.Usuario.Any(u => u.NombreUsuario == m.NombreUsuario))
                ModelState.AddModelError("NombreUsuario", "Ese usuario ya existe");

            if (!ModelState.IsValid)
            {
                CargarRoles(m.RolId);
                return View(m);
            }

            // La contraseña se guarda con SALT + HASH, nunca en texto plano
            string salt = Seguridad.GenerarSalt();
            var usuario = new Usuario
            {
                RolId = m.RolId,
                NombreUsuario = m.NombreUsuario,
                NombreCompleto = m.NombreCompleto,
                Correo = m.Correo,
                PasswordSalt = salt,
                PasswordHash = Seguridad.CalcularHash(m.Password, salt),
                Activo = m.Activo
            };
            db.Usuario.Add(usuario);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // EDITAR (muestra el formulario)
        public ActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index");
            var u = db.Usuario.Find(id);
            if (u == null) return HttpNotFound();

            CargarRoles(u.RolId);
            return View(new UsuarioViewModel
            {
                UsuarioId = u.UsuarioId,
                NombreUsuario = u.NombreUsuario,
                NombreCompleto = u.NombreCompleto,
                Correo = u.Correo,
                RolId = u.RolId,
                Activo = u.Activo
            });
        }

        // EDITAR (guarda)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UsuarioViewModel m)
        {
            var u = db.Usuario.Find(m.UsuarioId);
            if (u == null) return HttpNotFound();

            int miId = (int)Session["UsuarioId"];

            if (db.Usuario.Any(x => x.NombreUsuario == m.NombreUsuario && x.UsuarioId != m.UsuarioId))
                ModelState.AddModelError("NombreUsuario", "Ese usuario ya existe");

            // Para no quedarse sin acceso, el administrador no puede cambiarse a sí mismo el rol ni desactivarse
            if (m.UsuarioId == miId && !m.Activo)
                ModelState.AddModelError("Activo", "No puede desactivar su propio usuario");
            if (m.UsuarioId == miId && m.RolId != u.RolId)
                ModelState.AddModelError("RolId", "No puede cambiar su propio rol");

            if (!ModelState.IsValid)
            {
                CargarRoles(m.RolId);
                return View(m);
            }

            u.NombreUsuario = m.NombreUsuario;
            u.NombreCompleto = m.NombreCompleto;
            u.Correo = m.Correo;
            u.RolId = m.RolId;
            u.Activo = m.Activo;

            // Si escribió una contraseña nueva, se genera un salt nuevo y su hash
            if (!string.IsNullOrWhiteSpace(m.Password))
            {
                u.PasswordSalt = Seguridad.GenerarSalt();
                u.PasswordHash = Seguridad.CalcularHash(m.Password, u.PasswordSalt);
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ELIMINAR (pide confirmación)
        public ActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction("Index");
            var u = db.Usuario.Include(x => x.Rol).FirstOrDefault(x => x.UsuarioId == id);
            if (u == null) return HttpNotFound();
            return View(u);
        }

        // ELIMINAR (confirmado)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (id == (int)Session["UsuarioId"])
            {
                TempData["Error"] = "No puede eliminar su propio usuario.";
                return RedirectToAction("Index");
            }

            var u = db.Usuario.Find(id);
            if (u != null)
            {
                db.Usuario.Remove(u);
                try
                {
                    db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // Tiene cuentas, metas, etc. asociadas
                    TempData["Error"] = "No se puede eliminar: el usuario tiene datos asociados. Desactívelo en su lugar.";
                }
            }
            return RedirectToAction("Index");
        }

        // Llena la lista desplegable de roles
        private void CargarRoles(int? seleccionado)
        {
            ViewBag.Roles = new SelectList(db.Rol.OrderBy(r => r.Nombre).ToList(), "RolId", "Nombre", seleccionado);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
