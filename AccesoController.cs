using System.Linq;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Controllers
{
    public class AccesoController : Controller
    {
        // Conexión a la base de datos (la generó Entity Framework)
        private FinanzasPersonalesEntities db = new FinanzasPersonalesEntities();

        // Muestra la pantalla de login
        [HttpGet]
        public ActionResult Login()
        {
            if (Session["UsuarioId"] != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // Recibe usuario y contraseña
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            // 1. Buscar el usuario (LINQ)
            var usuario = db.Usuario.FirstOrDefault(u => u.NombreUsuario == modelo.NombreUsuario && u.Activo);

            // 2. Calcular el hash con el salt guardado y compararlo
            if (usuario == null ||
                Seguridad.CalcularHash(modelo.Password, usuario.PasswordSalt) != usuario.PasswordHash)
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
                return View(modelo);
            }

            // 3. Guardar los datos en la sesión
            Session["UsuarioId"] = usuario.UsuarioId;
            Session["NombreUsuario"] = usuario.NombreCompleto;
            Session["Rol"] = usuario.Rol.Nombre;

            return RedirectToAction("Index", "Home");
        }

        // Cerrar sesión
        public ActionResult Salir()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }

        // Pantalla cuando el rol no tiene permiso
        public ActionResult SinPermiso()
        {
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
