namespace U2_ProyectoBackend.DTOs
{
    public class CalificacionDTO
    {
        public int IdUsuario { get; set; }
        public int IdContenido { get; set; }
        public decimal Puntuacion { get; set; }
        public DateTime? FechaCalificacion { get; set; }
        public ContenidoDTO? Contenido { get; set; }
    }
}