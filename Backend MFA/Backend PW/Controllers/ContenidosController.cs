using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using U2_ProyectoBackend.Models;
using U2_ProyectoBackend.Services;

namespace U2_ProyectoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContenidosController : ControllerBase
    {
        private readonly IContenidoService _contenidoService;

        public ContenidosController(IContenidoService contenidoService)
        {
            _contenidoService = contenidoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _contenidoService.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var contenido = await _contenidoService.ObtenerPorId(id);
            if (contenido == null) return NotFound("Contenido no encontrado");
            return Ok(contenido);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Contenido nuevoContenido)
        {
            var contenidoCreado = await _contenidoService.Crear(nuevoContenido);
            return Created($"/api/Contenidos/{contenidoCreado.IdContenido}", contenidoCreado);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, [FromBody] Contenido contenidoActualizar)
        {
            var exito = await _contenidoService.Actualizar(id, contenidoActualizar);
            if (!exito) return NotFound("No se pudo actualizar el contenido");
            return Ok("Contenido actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var exito = await _contenidoService.Eliminar(id);
            if (!exito) return NotFound("No se pudo eliminar el contenido");
            return Ok("Contenido eliminado correctamente");
        }
    }
}
