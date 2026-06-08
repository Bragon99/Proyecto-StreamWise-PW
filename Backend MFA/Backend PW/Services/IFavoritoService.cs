using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Services
{
    public interface IFavoritoService
    {
        Task<IEnumerable<Favorito>> ObtenerTodos();
        Task<IEnumerable<Favorito>> ObtenerPorUsuario(int idUsuario);
        Task<Favorito?> ObtenerEspecifico(int idUsuario, int idContenido); 
        Task<bool> Agregar(Favorito nuevoFavorito);
        Task<bool> Eliminar(int idUsuario, int idContenido);
    }
}