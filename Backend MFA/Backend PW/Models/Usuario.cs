using System.ComponentModel.DataAnnotations;

namespace U2_ProyectoBackend.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required]
        public string? Nombre { get; set; }

        [Required]
        public string? Correo { get; set; }

        [Required]
        public string? Contrasena { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public string? Rol { get; set; } = "Usuario";
    }
}