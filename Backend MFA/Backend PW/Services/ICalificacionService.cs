using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Services
{
    public interface ICalificacionService
    {
        Task<IEnumerable<Calificacion>> ObtenerTodas();
        Task<IEnumerable<Calificacion>> ObtenerPorUsuario(int idUsuario);
        Task<Calificacion?> ObtenerEspecifico(int idUsuario, int idContenido); 
        Task<bool> Crear(Calificacion nuevaCalificacion);
        Task<bool> Actualizar(int idUsuario, int idContenido, decimal nuevaPuntuacion);
        Task<bool> Eliminar(int idUsuario, int idContenido);
    }
}