using System.ComponentModel.DataAnnotations;

namespace Test1.Models.ViewModels
{
    public class UsuarioViewModel
    {
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        public int UsuarioID { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [EmailAddress(ErrorMessage = "El campo {0} debe ser una dirección de correo electrónico válida.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        public DateOnly FechaRegistro { get; set; }
    }
}
