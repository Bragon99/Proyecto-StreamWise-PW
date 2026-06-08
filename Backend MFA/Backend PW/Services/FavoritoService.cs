using Microsoft.EntityFrameworkCore;
using U2_ProyectoBackend.Data;
using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Services
{
    public class FavoritoService : IFavoritoService
    {
        private readonly ApplicationDbContext _context;

        public FavoritoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Favorito>> ObtenerTodos()
        {
            return await _context.Favoritos
                .Include(f => f.Contenido!)
                .ThenInclude(c => c!.Genero)
                .ToListAsync();
        }

        public async Task<IEnumerable<Favorito>> ObtenerPorUsuario(int idUsuario)
        {
            return await _context.Favoritos
                .Where(f => f.IdUsuario == idUsuario)
                .Include(f => f.Contenido!)
                .ThenInclude(c => c!.Genero)
                .ToListAsync();
        }

        public async Task<Favorito?> ObtenerEspecifico(int idUsuario, int idContenido)
        {
            return await _context.Favoritos
                .FirstOrDefaultAsync(f => f.IdUsuario == idUsuario && f.IdContenido == idContenido);
        }

        public async Task<bool> Agregar(Favorito nuevoFavorito)
        {
            // Verificar si ya existe
            var existe = await _context.Favoritos
                .AnyAsync(f => f.IdUsuario == nuevoFavorito.IdUsuario && f.IdContenido == nuevoFavorito.IdContenido);

            if (existe) return false;

            nuevoFavorito.FechaAgregado = DateTime.Now;
            _context.Favoritos.Add(nuevoFavorito);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Eliminar(int idUsuario, int idContenido)
        {
            var favorito = await _context.Favoritos
                .FirstOrDefaultAsync(f => f.IdUsuario == idUsuario && f.IdContenido == idContenido);

            if (favorito == null) return false;

            _context.Favoritos.Remove(favorito);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}