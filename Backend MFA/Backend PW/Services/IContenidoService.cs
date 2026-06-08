using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Services
{
    public interface IContenidoService
    {
        Task<IEnumerable<Contenido>> ObtenerTodos();
        Task<Contenido?> ObtenerPorId(int id);
        Task<Contenido> Crear(Contenido nuevoContenido);
        Task<bool> Actualizar(int id, Contenido contenidoActualizar);
        Task<bool> Eliminar(int id);
    }
}
