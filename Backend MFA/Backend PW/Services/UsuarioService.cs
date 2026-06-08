using Microsoft.EntityFrameworkCore;
using U2_ProyectoBackend.Data;
using U2_ProyectoBackend.DTOs;
using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly ApplicationDbContext _context;

        public UsuarioService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UsuarioDTO>> ObtenerTodos()
        {
            return await _context.Usuarios
                .Select(u => new UsuarioDTO
                {
                    IdUsuario = u.IdUsuario,
                    Nombre = u.Nombre,
                    Correo = u.Correo,
                    FechaRegistro = u.FechaRegistro,
                    Rol = u.Rol ?? "Usuario"
                })
                .ToListAsync();
        }

        public async Task<Usuario?> ObtenerPorId(int id)
        {
            return await _context.Usuarios.FindAsync(id);
        }

        public async Task<Usuario> Crear(Usuario nuevoUsuario)
        {
            // Asignar rol por defecto
            if (string.IsNullOrEmpty(nuevoUsuario.Rol))
                nuevoUsuario.Rol = "Usuario";

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();
            return nuevoUsuario;
        }

        public async Task<bool> Actualizar(int id, Usuario usuarioActualizar)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return false;

            usuario.Nombre = usuarioActualizar.Nombre;
            usuario.Correo = usuarioActualizar.Correo;
            usuario.Rol = usuarioActualizar.Rol ?? usuario.Rol;  

            if (!string.IsNullOrEmpty(usuarioActualizar.Contrasena))
            {
                usuario.Contrasena = usuarioActualizar.Contrasena;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return false;

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<UsuarioDTO?> Login(string correo, string contrasena)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == correo && u.Contrasena == contrasena);

            if (usuario == null) return null;

            return new UsuarioDTO
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Correo = usuario.Correo,
                FechaRegistro = usuario.FechaRegistro,
                Rol = usuario.Rol ?? "Usuario"
            };
        }
    }
}