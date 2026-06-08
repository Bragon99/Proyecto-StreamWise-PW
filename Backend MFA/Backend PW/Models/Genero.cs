using System.ComponentModel.DataAnnotations;

namespace U2_ProyectoBackend.Models
{
    public class Genero
    {
        [Key]
        public int IdGenero { get; set; }

        [Required]
        public string? Nombre { get; set; }
    }
}