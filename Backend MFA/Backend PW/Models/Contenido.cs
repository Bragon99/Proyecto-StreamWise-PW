using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace U2_ProyectoBackend.Models
{
    public class Contenido
    {
        [Key]
        public int IdContenido { get; set; }

        [Required]
        public string? Titulo { get; set; }

        public string? TipoContenido { get; set; }

        public DateTime? FechaLanzamiento { get; set; }

        public int IdGenero { get; set; }

        [ForeignKey("IdGenero")]
        public Genero? Genero { get; set; }

        public string? Artista { get; set; }
        public string? Album { get; set; }
        public string? CoverArt { get; set; }
        public string? Descripcion { get; set; }
        public string? Director { get; set; }
        public string? Elenco { get; set; }
        [NotMapped]
        public double PromedioCalificacion { get; set; }
    }
}