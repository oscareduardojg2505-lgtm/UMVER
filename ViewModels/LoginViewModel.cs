using System.ComponentModel.DataAnnotations;

namespace LoginMvcMariaDb.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El usuario o email es obligatorio")]
        [Display(Name = "Email")]
        public string UsuarioOEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;
    }
}