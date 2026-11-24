using System.Web.Mvc;
using FinanzasPersonales.Helpers;

namespace FinanzasPersonales.Controllers
{
    public class HomeController : Controller
    {
        // Cualquier usuario con sesión iniciada puede entrar
        [AutorizarRol]
        public ActionResult Index()
        {
            return View();
        }
    }
}
