using Microsoft.EntityFrameworkCore;
using U2_ProyectoBackend.Data;
using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Services
{
    public class ContenidoService : IContenidoService
    {
        private readonly ApplicationDbContext _context;

        public ContenidoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Contenido>> ObtenerTodos()
        {
            var contenidos = await _context.Contenidos
                .Include(c => c.Genero)
                .ToListAsync();

            var promedios = await _context.Calificaciones
                .GroupBy(cal => cal.IdContenido)
                .Select(g => new
                {
                    IdContenido = g.Key,
                    Promedio = g.Average(cal => cal.Puntuacion)
                })
                .ToDictionaryAsync(x => x.IdContenido, x => x.Promedio);

            // asignamos el promedio a cada contenido
            foreach (var c in contenidos)
            {
                if (promedios.ContainsKey(c.IdContenido))
                    c.PromedioCalificacion = (double)promedios[c.IdContenido];
                else
                    c.PromedioCalificacion = 0;
            }

            return contenidos;
        }

        public async Task<Contenido?> ObtenerPorId(int id)
        {
            var contenido = await _context.Contenidos
                .Include(c => c.Genero)
                .FirstOrDefaultAsync(c => c.IdContenido == id);

            if (contenido != null)
            {
                var promedio = await _context.Calificaciones
                    .Where(cal => cal.IdContenido == id)
                    .AverageAsync(cal => (double?)cal.Puntuacion) ?? 0;

                contenido.PromedioCalificacion = promedio;
            }

            return contenido;
        }

        public async Task<Contenido> Crear(Contenido nuevoContenido)
        {
            _context.Contenidos.Add(nuevoContenido);
            await _context.SaveChangesAsync();
            return nuevoContenido;
        }

        public async Task<bool> Actualizar(int id, Contenido contenidoActualizar)
        {
            var contenido = await _context.Contenidos.FindAsync(id);
            if (contenido == null) return false;

            contenido.Titulo = contenidoActualizar.Titulo;
            contenido.TipoContenido = contenidoActualizar.TipoContenido;
            contenido.IdGenero = contenidoActualizar.IdGenero;
            contenido.FechaLanzamiento = contenidoActualizar.FechaLanzamiento;
            contenido.CoverArt = contenidoActualizar.CoverArt;
            contenido.Descripcion = contenidoActualizar.Descripcion;
            contenido.Director = contenidoActualizar.Director;
            contenido.Elenco = contenidoActualizar.Elenco;
            contenido.Artista = contenidoActualizar.Artista;
            contenido.Album = contenidoActualizar.Album;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var contenido = await _context.Contenidos.FindAsync(id);
            if (contenido == null) return false;

            _context.Contenidos.Remove(contenido);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}