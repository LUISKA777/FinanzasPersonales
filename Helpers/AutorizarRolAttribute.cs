using System.Linq;
using System.Web.Mvc;
using System.Web.Routing;

namespace FinanzasPersonales.Helpers
{
    // Filtro para proteger pantallas.
    // [AutorizarRol]                         -> basta con haber iniciado sesión
    // [AutorizarRol("Administrador")]        -> solo ese rol
    public class AutorizarRolAttribute : ActionFilterAttribute
    {
        private readonly string[] _roles;

        public AutorizarRolAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var rol = filterContext.HttpContext.Session["Rol"] as string;

            // No ha iniciado sesión -> al login
            if (rol == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Acceso", action = "Login" }));
                return;
            }

            // Inició sesión pero su rol no tiene permiso
            if (_roles.Length > 0 && !_roles.Contains(rol))
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Acceso", action = "SinPermiso" }));
            }
        }
    }
}
