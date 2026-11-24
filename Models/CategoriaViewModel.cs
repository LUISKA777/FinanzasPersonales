using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonales.Models
{
    // Datos del formulario de categorías (crear y editar)
    public class CategoriaViewModel
    {
        public int CategoriaId { get; set; }

        [Required(ErrorMessage = "Escriba el nombre de la categoría")]
        [StringLength(100)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo")]
        [RegularExpression("Ingreso|Gasto", ErrorMessage = "Tipo no válido")]
        [Display(Name = "Tipo")]
        public string Tipo { get; set; }
    }
}
