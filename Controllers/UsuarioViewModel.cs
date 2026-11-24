using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonales.Models
{
    // Datos del formulario de usuarios (crear y editar)
    public class UsuarioViewModel
    {
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "Escriba el nombre de usuario")]
        [StringLength(50)]
        [Display(Name = "Usuario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "Escriba el nombre completo")]
        [StringLength(100)]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; }

        [EmailAddress(ErrorMessage = "El correo no es válido")]
        [StringLength(100)]
        [Display(Name = "Correo")]
        public string Correo { get; set; }

        [DataType(DataType.Password)]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Seleccione un rol")]
        [Display(Name = "Rol")]
        public int RolId { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; }
    }
}
