using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.DTOs
{
    public class UsuarioDto
    {
        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Email { get; set; }
    }
}
