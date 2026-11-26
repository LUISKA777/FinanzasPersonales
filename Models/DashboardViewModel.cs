using System.Collections.Generic;

namespace FinanzasPersonales.Models
{
    // Datos que muestra el panel principal
    public class DashboardViewModel
    {
        public string NombreMes { get; set; }

        // Viene del servicio WCF
        public decimal SaldoTotal { get; set; }
        public string ErrorServicio { get; set; }

        // Resumen del mes (LINQ)
        public decimal IngresosMes { get; set; }
        public decimal GastosMes { get; set; }

        public decimal BalanceMes
        {
            get { return IngresosMes - GastosMes; }
        }

        public List<string> CategoriasExcedidas { get; set; }
        public List<TransaccionItemViewModel> Ultimas { get; set; }

        public DashboardViewModel()
        {
            CategoriasExcedidas = new List<string>();
            Ultimas = new List<TransaccionItemViewModel>();
        }
    }
}
