using System.ServiceModel;

namespace FinanzasPersonales
{
    // CONTRATO del servicio WCF: lista lo que el servicio ofrece
    [ServiceContract]
    public interface IServicioFinanzas
    {
        // Devuelve el saldo total de todas las cuentas de un usuario
        [OperationContract]
        decimal ObtenerSaldoTotal(int usuarioId);
    }
}
