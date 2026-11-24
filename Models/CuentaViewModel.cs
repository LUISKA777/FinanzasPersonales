using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonales.Models
{
    // Datos del formulario de cuentas (crear y editar)
    public class CuentaViewModel
    {
        public int CuentaId { get; set; }

        [Required(ErrorMessage = "Escriba el nombre de la cuenta")]
        [StringLength(100)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo de cuenta")]
        [RegularExpression("Efectivo|Banco|Tarjeta", ErrorMessage = "Tipo de cuenta no válido")]
        [Display(Name = "Tipo")]
        public string Tipo { get; set; }

        [Required(ErrorMessage = "Escriba el saldo inicial")]
        [Range(0, 999999999, ErrorMessage = "El saldo inicial debe ser 0 o mayor")]
        [Display(Name = "Saldo inicial")]
        public decimal SaldoInicial { get; set; }
    }

    // Una fila de la lista de cuentas, con su saldo actual ya calculado
    public class CuentaListaViewModel
    {
        public int CuentaId { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public decimal SaldoInicial { get; set; }
        public decimal Saldo { get; set; }
    }
}
