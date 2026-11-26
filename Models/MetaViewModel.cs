using System;
using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonales.Models
{
    // Formulario de metas de ahorro
    public class MetaViewModel
    {
        public int MetaId { get; set; }

        [Required(ErrorMessage = "Escriba el nombre de la meta")]
        [StringLength(100)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Escriba el monto objetivo")]
        [Range(0.01, 999999999, ErrorMessage = "El monto debe ser mayor que 0")]
        [Display(Name = "Monto objetivo")]
        public decimal MontoObjetivo { get; set; }

        [Display(Name = "Fecha límite (opcional)")]
        public DateTime? FechaLimite { get; set; }
    }

    // Formulario para aportar dinero a una meta
    public class AporteViewModel
    {
        public int MetaId { get; set; }
        public string NombreMeta { get; set; }
        public decimal MontoObjetivo { get; set; }
        public decimal MontoAhorrado { get; set; }

        public decimal Faltante
        {
            get { return MontoObjetivo - MontoAhorrado; }
        }

        [Required(ErrorMessage = "Escriba el monto del aporte")]
        [Range(0.01, 999999999, ErrorMessage = "El monto debe ser mayor que 0")]
        [Display(Name = "Monto del aporte")]
        public decimal Monto { get; set; }
    }
}
