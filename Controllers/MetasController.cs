using System.Linq;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Controllers
{
    [AutorizarRol("Usuario")]
    public class MetasController : Controller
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
            var lista = db.MetaAhorro.Where(m => m.UsuarioId == uid).OrderBy(m => m.Nombre).ToList();
            return View(lista);
        }

        // CREAR
        public ActionResult Create()
        {
            return View(new MetaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MetaViewModel m)
        {
            int uid = UsuarioActual;
            if (db.MetaAhorro.Any(x => x.UsuarioId == uid && x.Nombre == m.Nombre))
                ModelState.AddModelError("Nombre", "Ya tiene una meta con ese nombre");

            if (!ModelState.IsValid) return View(m);

            db.MetaAhorro.Add(new MetaAhorro
            {
                UsuarioId = uid,
                Nombre = m.Nombre,
                MontoObjetivo = m.MontoObjetivo,
                MontoAhorrado = 0,
                FechaLimite = m.FechaLimite
            });
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // EDITAR (lo ahorrado solo cambia con los aportes)
        public ActionResult Edit(int? id)
        {
            int uid = UsuarioActual;
            var meta = db.MetaAhorro.FirstOrDefault(x => x.MetaId == id && x.UsuarioId == uid);
            if (meta == null) return HttpNotFound();

            return View(new MetaViewModel
            {
                MetaId = meta.MetaId,
                Nombre = meta.Nombre,
                MontoObjetivo = meta.MontoObjetivo,
                FechaLimite = meta.FechaLimite
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MetaViewModel m)
        {
            int uid = UsuarioActual;
            var meta = db.MetaAhorro.FirstOrDefault(x => x.MetaId == m.MetaId && x.UsuarioId == uid);
            if (meta == null) return HttpNotFound();

            if (db.MetaAhorro.Any(x => x.UsuarioId == uid && x.Nombre == m.Nombre && x.MetaId != m.MetaId))
                ModelState.AddModelError("Nombre", "Ya tiene una meta con ese nombre");

            if (m.MontoObjetivo < meta.MontoAhorrado)
                ModelState.AddModelError("MontoObjetivo", "El objetivo no puede ser menor que lo ya ahorrado (" + meta.MontoAhorrado.ToString("N2") + ")");

            if (!ModelState.IsValid) return View(m);

            meta.Nombre = m.Nombre;
            meta.MontoObjetivo = m.MontoObjetivo;
            meta.FechaLimite = m.FechaLimite;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // APORTAR dinero a una meta
        public ActionResult Aportar(int? id)
        {
            int uid = UsuarioActual;
            var meta = db.MetaAhorro.FirstOrDefault(x => x.MetaId == id && x.UsuarioId == uid);
            if (meta == null) return HttpNotFound();

            return View(new AporteViewModel
            {
                MetaId = meta.MetaId,
                NombreMeta = meta.Nombre,
                MontoObjetivo = meta.MontoObjetivo,
                MontoAhorrado = meta.MontoAhorrado
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Aportar(AporteViewModel m)
        {
            int uid = UsuarioActual;
            var meta = db.MetaAhorro.FirstOrDefault(x => x.MetaId == m.MetaId && x.UsuarioId == uid);
            if (meta == null) return HttpNotFound();

            // Se vuelven a leer los datos de la meta por si cambiaron
            m.NombreMeta = meta.Nombre;
            m.MontoObjetivo = meta.MontoObjetivo;
            m.MontoAhorrado = meta.MontoAhorrado;

            if (m.Monto > m.Faltante)
                ModelState.AddModelError("Monto", "El aporte supera lo que falta para la meta (" + m.Faltante.ToString("N2") + ")");

            if (!ModelState.IsValid) return View(m);

            meta.MontoAhorrado += m.Monto;
            db.SaveChanges();

            TempData["Ok"] = meta.MontoAhorrado >= meta.MontoObjetivo
                ? "¡Felicidades! Cumplió la meta \"" + meta.Nombre + "\"."
                : "Aporte registrado en \"" + meta.Nombre + "\".";
            return RedirectToAction("Index");
        }

        // ELIMINAR
        public ActionResult Delete(int? id)
        {
            int uid = UsuarioActual;
            var meta = db.MetaAhorro.FirstOrDefault(x => x.MetaId == id && x.UsuarioId == uid);
            if (meta == null) return HttpNotFound();
            return View(meta);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int uid = UsuarioActual;
            var meta = db.MetaAhorro.FirstOrDefault(x => x.MetaId == id && x.UsuarioId == uid);
            if (meta != null)
            {
                db.MetaAhorro.Remove(meta);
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
