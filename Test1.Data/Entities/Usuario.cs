using System.ComponentModel.DataAnnotations;

namespace Test1.Data.Entities
{
    public class Usuario
    {
        [Key]
        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public DateOnly FechaRegistro { get; set; }
    }
}
