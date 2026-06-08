using Microsoft.EntityFrameworkCore;
using U2_ProyectoBackend.Data;
using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Services
{
    public class GeneroService : IGeneroService
    {
        private readonly ApplicationDbContext _context;

        public GeneroService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Genero>> ObtenerTodos()
        {
            return await _context.Generos.ToListAsync();
        }

        public async Task<Genero?> ObtenerPorId(int id)
        {
            return await _context.Generos.FindAsync(id);
        }

        public async Task<Genero> Crear(Genero nuevoGenero)
        {
            _context.Generos.Add(nuevoGenero);
            await _context.SaveChangesAsync();
            return nuevoGenero;
        }

        public async Task<bool> Actualizar(int id, Genero generoActualizar)
        {
            var genero = await _context.Generos.FindAsync(id);
            if (genero == null) return false;

            genero.Nombre = generoActualizar.Nombre;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var genero = await _context.Generos.FindAsync(id);
            if (genero == null) return false;

            _context.Generos.Remove(genero);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}