using System.ServiceModel;

namespace FinanzasPersonales
{
    [ServiceContract]
    public interface IServicioFinanzas
    {
        [OperationContract]
        decimal ObtenerSaldoTotal(int usuarioId);
    }
}