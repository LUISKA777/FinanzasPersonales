using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Controllers
{
    [AutorizarRol("Usuario")]
    public class PresupuestosController : Controller
    {
        private FinanzasPersonalesEntities db = new FinanzasPersonalesEntities();

        private int UsuarioActual
        {
            get { return (int)Session["UsuarioId"]; }
        }

        // LISTAR los presupuestos de un mes, con lo gastado (LINQ)
        public ActionResult Index(int? mes, int? anio)
        {
            int uid = UsuarioActual;
            int m = (mes.HasValue && mes.Value >= 1 && mes.Value <= 12) ? mes.Value : DateTime.Today.Month;
            int a = (anio.HasValue && anio.Value >= 2000 && anio.Value <= 2100) ? anio.Value : DateTime.Today.Year;

            DateTime inicio = new DateTime(a, m, 1);
            DateTime fin = inicio.AddMonths(1);

            var lista = db.Presupuesto
                .Where(p => p.Categoria.UsuarioId == uid && p.Mes == m && p.Anio == a)
                .OrderBy(p => p.Categoria.Nombre)
                .Select(p => new PresupuestoListaViewModel
                {
                    PresupuestoId = p.PresupuestoId,
                    Categoria = p.Categoria.Nombre,
                    Mes = p.Mes,
                    Anio = p.Anio,
                    Limite = p.MontoLimite,
                    // Suma de los gastos de esa categoría en ese mes
                    Gastado = p.Categoria.Transaccion
                        .Where(t => t.Tipo == "Gasto" && t.Fecha >= inicio && t.Fecha < fin)
                        .Sum(t => (decimal?)t.Monto) ?? 0
                })
                .ToList();

            ViewBag.Mes = m;
            ViewBag.Anio = a;
            ViewBag.Meses = Meses.Lista(m);
            return View(lista);
        }

        // CREAR
        public ActionResult Create()
        {
            CargarListas(DateTime.Today.Month);
            return View(new PresupuestoViewModel { Mes = DateTime.Today.Month, Anio = DateTime.Today.Year });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PresupuestoViewModel m)
        {
            Validar(m);
            if (!ModelState.IsValid)
            {
                CargarListas(m.Mes);
                return View(m);
            }

            db.Presupuesto.Add(new Presupuesto
            {
                CategoriaId = m.CategoriaId,
                Mes = m.Mes,
                Anio = m.Anio,
                MontoLimite = m.MontoLimite
            });
            db.SaveChanges();
            return RedirectToAction("Index", new { mes = m.Mes, anio = m.Anio });
        }

        // EDITAR
        public ActionResult Edit(int? id)
        {
            int uid = UsuarioActual;
            var p = db.Presupuesto.FirstOrDefault(x => x.PresupuestoId == id && x.Categoria.UsuarioId == uid);
            if (p == null) return HttpNotFound();

            CargarListas(p.Mes);
            return View(new PresupuestoViewModel
            {
                PresupuestoId = p.PresupuestoId,
                CategoriaId = p.CategoriaId,
                Mes = p.Mes,
                Anio = p.Anio,
                MontoLimite = p.MontoLimite
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PresupuestoViewModel m)
        {
            int uid = UsuarioActual;
            var p = db.Presupuesto.FirstOrDefault(x => x.PresupuestoId == m.PresupuestoId && x.Categoria.UsuarioId == uid);
            if (p == null) return HttpNotFound();

            Validar(m);
            if (!ModelState.IsValid)
            {
                CargarListas(m.Mes);
                return View(m);
            }

            p.CategoriaId = m.CategoriaId;
            p.Mes = m.Mes;
            p.Anio = m.Anio;
            p.MontoLimite = m.MontoLimite;
            db.SaveChanges();
            return RedirectToAction("Index", new { mes = m.Mes, anio = m.Anio });
        }

        // ELIMINAR
        public ActionResult Delete(int? id)
        {
            int uid = UsuarioActual;
            var p = db.Presupuesto.Include(x => x.Categoria)
                .FirstOrDefault(x => x.PresupuestoId == id && x.Categoria.UsuarioId == uid);
            if (p == null) return HttpNotFound();
            return View(p);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int uid = UsuarioActual;
            var p = db.Presupuesto.FirstOrDefault(x => x.PresupuestoId == id && x.Categoria.UsuarioId == uid);
            int mes = DateTime.Today.Month, anio = DateTime.Today.Year;
            if (p != null)
            {
                mes = p.Mes;
                anio = p.Anio;
                db.Presupuesto.Remove(p);
                db.SaveChanges();
            }
            return RedirectToAction("Index", new { mes = mes, anio = anio });
        }

        // Reglas: la categoría es del usuario y es de tipo Gasto; no se repite categoría + mes + año
        private void Validar(PresupuestoViewModel m)
        {
            int uid = UsuarioActual;

            if (!db.Categoria.Any(c => c.CategoriaId == m.CategoriaId && c.UsuarioId == uid && c.Tipo == "Gasto"))
                ModelState.AddModelError("CategoriaId", "Seleccione una categoría de gasto válida");

            if (db.Presupuesto.Any(p => p.CategoriaId == m.CategoriaId && p.Mes == m.Mes && p.Anio == m.Anio
                                        && p.PresupuestoId != m.PresupuestoId))
                ModelState.AddModelError("CategoriaId", "Ya existe un presupuesto para esa categoría en ese mes");
        }

        private void CargarListas(int mes)
        {
            int uid = UsuarioActual;
            ViewBag.Categorias = new SelectList(
                db.Categoria.Where(c => c.UsuarioId == uid && c.Tipo == "Gasto").OrderBy(c => c.Nombre).ToList(),
                "CategoriaId", "Nombre");
            ViewBag.MesesLista = Meses.Lista(mes);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
