using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Services
{
    public interface IGeneroService
    {
        Task<IEnumerable<Genero>> ObtenerTodos();
        Task<Genero?> ObtenerPorId(int id);
        Task<Genero> Crear(Genero nuevoGenero);
        Task<bool> Actualizar(int id, Genero generoActualizar);
        Task<bool> Eliminar(int id);
    }
}
