using Microsoft.EntityFrameworkCore;
using U2_ProyectoBackend.Data;
using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Services
{
    public class CalificacionService : ICalificacionService
    {
        private readonly ApplicationDbContext _context;

        public CalificacionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Calificacion>> ObtenerTodas()
        {
            return await _context.Calificaciones
                .Include(c => c.Contenido)
                .ToListAsync();
        }

        public async Task<IEnumerable<Calificacion>> ObtenerPorUsuario(int idUsuario)
        {
            return await _context.Calificaciones
                .Where(c => c.IdUsuario == idUsuario)
                .Include(c => c.Contenido)
                .ToListAsync();
        }

        public async Task<Calificacion?> ObtenerEspecifico(int idUsuario, int idContenido)
        {
            return await _context.Calificaciones
                .FirstOrDefaultAsync(c => c.IdUsuario == idUsuario && c.IdContenido == idContenido);
        }

        public async Task<bool> Crear(Calificacion nuevaCalificacion)
        {
            var existe = await _context.Calificaciones
                .AnyAsync(c => c.IdUsuario == nuevaCalificacion.IdUsuario && c.IdContenido == nuevaCalificacion.IdContenido);

            if (existe) return false;

            nuevaCalificacion.FechaCalificacion = DateTime.Now;
            _context.Calificaciones.Add(nuevaCalificacion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Actualizar(int idUsuario, int idContenido, decimal nuevaPuntuacion)
        {
            var calificacion = await _context.Calificaciones
                .FirstOrDefaultAsync(c => c.IdUsuario == idUsuario && c.IdContenido == idContenido);

            if (calificacion == null) return false;

            calificacion.Puntuacion = nuevaPuntuacion;
            calificacion.FechaCalificacion = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Eliminar(int idUsuario, int idContenido)
        {
            var calificacion = await _context.Calificaciones
                .FirstOrDefaultAsync(c => c.IdUsuario == idUsuario && c.IdContenido == idContenido);

            if (calificacion == null) return false;

            _context.Calificaciones.Remove(calificacion);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}