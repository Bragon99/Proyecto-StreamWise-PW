namespace U2_ProyectoBackend.DTOs
{
    public class FavoritoDTO
    {
        public int IdUsuario { get; set; }
        public int IdContenido { get; set; }
        public DateTime? FechaAgregado { get; set; }
        public ContenidoDTO? Contenido { get; set; }
    }
}