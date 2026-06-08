namespace U2_ProyectoBackend.DTOs
{
    public class UsuarioDTO
    {
        public int IdUsuario { get; set; }
        public string? Nombre { get; set; }
        public string? Correo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string? Rol { get; set; } 
    }
}