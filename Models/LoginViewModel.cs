using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonales.Models
{
    // Datos que se piden en la pantalla de login
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Escriba el usuario")]
        [Display(Name = "Usuario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "Escriba la contraseña")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }
    }
}
