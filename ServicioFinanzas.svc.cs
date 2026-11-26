using System.Linq;

namespace FinanzasPersonales
{
    // IMPLEMENTACIÓN del servicio WCF
    public class ServicioFinanzas : IServicioFinanzas
    {
        public decimal ObtenerSaldoTotal(int usuarioId)
        {
            using (var db = new FinanzasPersonalesEntities())
            {
                // Saldo total = saldos iniciales + ingresos - gastos de todas sus cuentas
                decimal inicial = db.Cuenta
                    .Where(c => c.UsuarioId == usuarioId)
                    .Sum(c => (decimal?)c.SaldoInicial) ?? 0;

                decimal ingresos = db.Transaccion
                    .Where(t => t.Cuenta.UsuarioId == usuarioId && t.Tipo == "Ingreso")
                    .Sum(t => (decimal?)t.Monto) ?? 0;

                decimal gastos = db.Transaccion
                    .Where(t => t.Cuenta.UsuarioId == usuarioId && t.Tipo == "Gasto")
                    .Sum(t => (decimal?)t.Monto) ?? 0;

                return inicial + ingresos - gastos;
            }
        }
    }
}
