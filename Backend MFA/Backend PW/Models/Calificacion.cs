using System.ComponentModel.DataAnnotations.Schema;

namespace U2_ProyectoBackend.Models
{
    public class Calificacion
    {
        public int IdUsuario { get; set; }
        public int IdContenido { get; set; }
        public decimal Puntuacion { get; set; }
        public DateTime? FechaCalificacion { get; set; } = DateTime.Now;

        [ForeignKey("IdContenido")]
        public Contenido? Contenido { get; set; }
    }
}