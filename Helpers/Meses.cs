using System.Linq;
using System.Web.Mvc;

namespace FinanzasPersonales.Helpers
{
    // Nombres de los meses y lista desplegable de meses
    public static class Meses
    {
        public static readonly string[] Nombres =
        {
            "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
            "Julio", "Agosto", "Setiembre", "Octubre", "Noviembre", "Diciembre"
        };

        public static string Nombre(int mes)
        {
            return (mes >= 1 && mes <= 12) ? Nombres[mes - 1] : "";
        }

        public static SelectList Lista(int? seleccionado)
        {
            var items = Nombres.Select((n, i) => new { Valor = i + 1, Nombre = n });
            return new SelectList(items, "Valor", "Nombre", seleccionado);
        }
    }
}
