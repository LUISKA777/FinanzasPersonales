using System;
using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonales.Models
{
    // Formulario de deudas
    public class DeudaViewModel
    {
        public int DeudaId { get; set; }

        [Required(ErrorMessage = "Escriba la descripción")]
        [StringLength(200)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "Escriba a quién se le debe")]
        [StringLength(100)]
        [Display(Name = "Acreedor (a quién se le debe)")]
        public string Acreedor { get; set; }

        [Required(ErrorMessage = "Escriba el monto")]
        [Range(0.01, 999999999, ErrorMessage = "El monto debe ser mayor que 0")]
        [Display(Name = "Monto total")]
        public decimal MontoTotal { get; set; }

        [Display(Name = "Fecha de vencimiento (opcional)")]
        public DateTime? FechaVencimiento { get; set; }
    }
}
