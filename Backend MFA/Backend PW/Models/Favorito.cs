using System.ComponentModel.DataAnnotations.Schema;

namespace U2_ProyectoBackend.Models
{
    public class Favorito
    {
        public int IdUsuario { get; set; }
        public int IdContenido { get; set; }
        public DateTime? FechaAgregado { get; set; } = DateTime.Now;

        [ForeignKey("IdContenido")]
        public Contenido? Contenido { get; set; }
    }
}