using System;
using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonales.Models
{
    // Formulario de presupuestos
    public class PresupuestoViewModel
    {
        public int PresupuestoId { get; set; }

        [Required(ErrorMessage = "Seleccione la categoría")]
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }

        [Required(ErrorMessage = "Seleccione el mes")]
        [Range(1, 12, ErrorMessage = "Mes no válido")]
        [Display(Name = "Mes")]
        public int Mes { get; set; }

        [Required(ErrorMessage = "Escriba el año")]
        [Range(2000, 2100, ErrorMessage = "Año no válido")]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "Escriba el monto límite")]
        [Range(0.01, 999999999, ErrorMessage = "El monto debe ser mayor que 0")]
        [Display(Name = "Monto límite")]
        public decimal MontoLimite { get; set; }
    }

    // Una fila de la lista de presupuestos, con lo gastado ya calculado
    public class PresupuestoListaViewModel
    {
        public int PresupuestoId { get; set; }
        public string Categoria { get; set; }
        public int Mes { get; set; }
        public int Anio { get; set; }
        public decimal Limite { get; set; }
        public decimal Gastado { get; set; }

        public decimal Disponible
        {
            get { return Limite - Gastado; }
        }

        // Porcentaje del límite que ya se gastó
        public int Porcentaje
        {
            get { return Limite > 0 ? (int)Math.Round(Gastado * 100 / Limite) : 0; }
        }
    }
}
