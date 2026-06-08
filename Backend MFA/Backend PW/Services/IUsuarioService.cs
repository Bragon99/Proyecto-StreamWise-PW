using U2_ProyectoBackend.DTOs;
using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Services
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDTO>> ObtenerTodos();  
        Task<Usuario?> ObtenerPorId(int id);
        Task<Usuario> Crear(Usuario nuevoUsuario);
        Task<bool> Actualizar(int id, Usuario usuarioActualizar);
        Task<bool> Eliminar(int id);
        Task<UsuarioDTO?> Login(string correo, string contrasena); 
    }
}