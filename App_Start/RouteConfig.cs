using System.Web.Mvc;
using System.Web.Routing;

namespace FinanzasPersonales
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // La primera pantalla del sistema es el login
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Acceso", action = "Login", id = UrlParameter.Optional }
            );
        }
    }
}
