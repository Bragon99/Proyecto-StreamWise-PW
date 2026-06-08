using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using U2_ProyectoBackend.Models;
using U2_ProyectoBackend.Services;

namespace U2_ProyectoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalificacionesController : ControllerBase
    {
        private readonly ICalificacionService _calificacionService;

        public CalificacionesController(ICalificacionService calificacionService)
        {
            _calificacionService = calificacionService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _calificacionService.ObtenerTodas());
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<IActionResult> GetPorUsuario(int idUsuario)
        {
            var calificaciones = await _calificacionService.ObtenerPorUsuario(idUsuario);
            return Ok(calificaciones);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Calificacion nuevaCalificacion)
        {
            if (nuevaCalificacion.Puntuacion < 1 || nuevaCalificacion.Puntuacion > 5)
                return BadRequest("La puntuación debe ser entre 1.0 y 5.0");

            var exito = await _calificacionService.Crear(nuevaCalificacion);
            if (!exito) return BadRequest("No se pudo registrar la calificación (quizá ya existe).");

            return Ok("Calificación registrada correctamente");
        }

        // PATCH: api/Calificaciones/usuario/1/contenido/5
        [HttpPatch("usuario/{idUsuario}/contenido/{idContenido}")]
        public async Task<IActionResult> Patch(int idUsuario, int idContenido, [FromBody] Calificacion calificacionActualizar)
        {
            if (calificacionActualizar.Puntuacion < 1 || calificacionActualizar.Puntuacion > 5)
                return BadRequest("La puntuación debe ser entre 1.0 y 5.0");

            var exito = await _calificacionService.Actualizar(idUsuario, idContenido, calificacionActualizar.Puntuacion);
            if (!exito) return NotFound("No se encontró la calificación para actualizar.");

            return Ok("Calificación actualizada correctamente");
        }

        [HttpDelete("usuario/{idUsuario}/contenido/{idContenido}")]
        public async Task<IActionResult> Delete(int idUsuario, int idContenido)
        {
            var exito = await _calificacionService.Eliminar(idUsuario, idContenido);
            if (!exito) return NotFound("No se encontró la calificación para eliminar.");

            return Ok("Calificación eliminada correctamente");
        }
    }
}
