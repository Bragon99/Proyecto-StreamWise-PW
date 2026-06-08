namespace U2_ProyectoBackend.DTOs
{
    public class ContenidoDTO
    {
        public int IdContenido { get; set; }
        public string? Titulo { get; set; }
        public string? TipoContenido { get; set; }
        public DateTime? FechaLanzamiento { get; set; }
        public int IdGenero { get; set; }
        public string? NombreGenero { get; set; }
        public decimal? PromedioCalificacion { get; set; }
        public string? Artista { get; set; }
        public string? Album { get; set; }
        public string? CoverArt { get; set; }
        public string? Descripcion { get; set; }
        public string? Director { get; set; }
        public string? Elenco { get; set; }
    }
}