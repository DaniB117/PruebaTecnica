using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Entities
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
