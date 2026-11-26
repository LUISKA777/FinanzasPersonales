using System.Linq;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Controllers
{
    [AutorizarRol("Usuario")]
    public class DeudasController : Controller
    {
        private FinanzasPersonalesEntities db = new FinanzasPersonalesEntities();

        private int UsuarioActual
        {
            get { return (int)Session["UsuarioId"]; }
        }

        // LISTAR (primero las pendientes, por fecha de vencimiento)
        public ActionResult Index()
        {
            int uid = UsuarioActual;
            var lista = db.Deuda.Where(d => d.UsuarioId == uid)
                .OrderBy(d => d.Pagada).ThenBy(d => d.FechaVencimiento)
                .ToList();
            return View(lista);
        }

        // CREAR
        public ActionResult Create()
        {
            return View(new DeudaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DeudaViewModel m)
        {
            if (!ModelState.IsValid) return View(m);

            db.Deuda.Add(new Deuda
            {
                UsuarioId = UsuarioActual,
                Descripcion = m.Descripcion,
                Acreedor = m.Acreedor,
                MontoTotal = m.MontoTotal,
                FechaVencimiento = m.FechaVencimiento,
                Pagada = false
            });
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // EDITAR
        public ActionResult Edit(int? id)
        {
            int uid = UsuarioActual;
            var d = db.Deuda.FirstOrDefault(x => x.DeudaId == id && x.UsuarioId == uid);
            if (d == null) return HttpNotFound();

            return View(new DeudaViewModel
            {
                DeudaId = d.DeudaId,
                Descripcion = d.Descripcion,
                Acreedor = d.Acreedor,
                MontoTotal = d.MontoTotal,
                FechaVencimiento = d.FechaVencimiento
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(DeudaViewModel m)
        {
            int uid = UsuarioActual;
            var d = db.Deuda.FirstOrDefault(x => x.DeudaId == m.DeudaId && x.UsuarioId == uid);
            if (d == null) return HttpNotFound();

            if (!ModelState.IsValid) return View(m);

            d.Descripcion = m.Descripcion;
            d.Acreedor = m.Acreedor;
            d.MontoTotal = m.MontoTotal;
            d.FechaVencimiento = m.FechaVencimiento;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // MARCAR COMO PAGADA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Pagar(int id)
        {
            int uid = UsuarioActual;
            var d = db.Deuda.FirstOrDefault(x => x.DeudaId == id && x.UsuarioId == uid);
            if (d != null && !d.Pagada)
            {
                d.Pagada = true;
                db.SaveChanges();
                TempData["Ok"] = "La deuda \"" + d.Descripcion + "\" se marcó como pagada.";
            }
            return RedirectToAction("Index");
        }

        // ELIMINAR
        public ActionResult Delete(int? id)
        {
            int uid = UsuarioActual;
            var d = db.Deuda.FirstOrDefault(x => x.DeudaId == id && x.UsuarioId == uid);
            if (d == null) return HttpNotFound();
            return View(d);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int uid = UsuarioActual;
            var d = db.Deuda.FirstOrDefault(x => x.DeudaId == id && x.UsuarioId == uid);
            if (d != null)
            {
                db.Deuda.Remove(d);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
