using System;
using System.Linq;
using System.ServiceModel;
using System.Web.Mvc;
using FinanzasPersonales.Helpers;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Controllers
{
    public class HomeController : Controller
    {
        // Cualquier usuario con sesión iniciada puede entrar
        [AutorizarRol]
        public ActionResult Index()
        {
            // El administrador solo ve una bienvenida
            if ((string)Session["Rol"] != "Usuario")
                return View("Bienvenida");

            int uid = (int)Session["UsuarioId"];
            var vm = new DashboardViewModel();

            // 1. SALDO TOTAL: se le pide al servicio WCF
            try
            {
                vm.SaldoTotal = ObtenerSaldoPorWcf(uid);
            }
            catch (Exception)
            {
                vm.ErrorServicio = "No se pudo consultar el servicio WCF.";
            }

            // 2. RESUMEN DEL MES: consultas con LINQ
            DateTime inicio = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime fin = inicio.AddMonths(1);
            int mes = inicio.Month;
            int anio = inicio.Year;
            vm.NombreMes = Meses.Nombre(mes) + " de " + anio;

            using (var db = new FinanzasPersonalesEntities())
            {
                vm.IngresosMes = db.Transaccion
                    .Where(t => t.Cuenta.UsuarioId == uid && t.Tipo == "Ingreso" && t.Fecha >= inicio && t.Fecha < fin)
                    .Sum(t => (decimal?)t.Monto) ?? 0;

                vm.GastosMes = db.Transaccion
                    .Where(t => t.Cuenta.UsuarioId == uid && t.Tipo == "Gasto" && t.Fecha >= inicio && t.Fecha < fin)
                    .Sum(t => (decimal?)t.Monto) ?? 0;

                // 3. ALERTAS: categorías que ya pasaron su presupuesto de este mes
                vm.CategoriasExcedidas = db.Presupuesto
                    .Where(p => p.Categoria.UsuarioId == uid && p.Mes == mes && p.Anio == anio &&
                        (p.Categoria.Transaccion
                            .Where(t => t.Tipo == "Gasto" && t.Fecha >= inicio && t.Fecha < fin)
                            .Sum(t => (decimal?)t.Monto) ?? 0) > p.MontoLimite)
                    .Select(p => p.Categoria.Nombre)
                    .ToList();

                // 4. ÚLTIMAS 5 TRANSACCIONES
                vm.Ultimas = db.Transaccion
                    .Where(t => t.Cuenta.UsuarioId == uid)
                    .OrderByDescending(t => t.Fecha).ThenByDescending(t => t.TransaccionId)
                    .Take(5)
                    .Select(t => new TransaccionItemViewModel
                    {
                        TransaccionId = t.TransaccionId,
                        Fecha = t.Fecha,
                        Cuenta = t.Cuenta.Nombre,
                        Categoria = t.Categoria.Nombre,
                        Tipo = t.Tipo,
                        Monto = t.Monto,
                        Descripcion = t.Descripcion
                    })
                    .ToList();
            }

            return View(vm);
        }

        // Llama al servicio WCF (ServicioFinanzas.svc) para pedir el saldo total
        private decimal ObtenerSaldoPorWcf(int usuarioId)
        {
            string url = Request.Url.GetLeftPart(UriPartial.Authority) + Url.Content("~/ServicioFinanzas.svc");

            // Si el sitio usa HTTPS, el servicio también
            BasicHttpBinding binding = Request.IsSecureConnection
                ? new BasicHttpBinding(BasicHttpSecurityMode.Transport)
                : new BasicHttpBinding();

            var fabrica = new ChannelFactory<IServicioFinanzas>(binding, new EndpointAddress(url));
            IServicioFinanzas canal = fabrica.CreateChannel();
            try
            {
                decimal saldo = canal.ObtenerSaldoTotal(usuarioId);
                ((IClientChannel)canal).Close();
                fabrica.Close();
                return saldo;
            }
            catch
            {
                ((IClientChannel)canal).Abort();
                fabrica.Abort();
                throw;
            }
        }
    }
}
