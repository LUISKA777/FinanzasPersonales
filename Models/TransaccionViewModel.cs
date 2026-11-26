using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace FinanzasPersonales.Models
{
    // Datos del formulario de transacciones (crear y editar)
    public class TransaccionViewModel
    {
        public int TransaccionId { get; set; }

        [Required(ErrorMessage = "Seleccione la cuenta")]
        [Display(Name = "Cuenta")]
        public int CuentaId { get; set; }

        [Required(ErrorMessage = "Seleccione la categoría")]
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }

        [Required]
        [RegularExpression("Ingreso|Gasto", ErrorMessage = "Tipo no válido")]
        public string Tipo { get; set; }

        [Required(ErrorMessage = "Escriba el monto")]
        [Range(0.01, 999999999, ErrorMessage = "El monto debe ser mayor que 0")]
        [Display(Name = "Monto")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "Seleccione la fecha")]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; }

        [StringLength(200)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }

    // Una fila de la lista
    public class TransaccionItemViewModel
    {
        public int TransaccionId { get; set; }
        public DateTime Fecha { get; set; }
        public string Cuenta { get; set; }
        public string Categoria { get; set; }
        public string Tipo { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; }
    }

    // La lista completa con sus totales (lo que devuelve el filtro Ajax)
    public class ListaTransaccionesViewModel
    {
        public List<TransaccionItemViewModel> Items { get; set; }

        public decimal TotalIngresos
        {
            get { return Items.Where(i => i.Tipo == "Ingreso").Sum(i => i.Monto); }
        }

        public decimal TotalGastos
        {
            get { return Items.Where(i => i.Tipo == "Gasto").Sum(i => i.Monto); }
        }
    }
}
