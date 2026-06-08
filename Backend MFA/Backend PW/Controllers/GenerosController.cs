using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using U2_ProyectoBackend.Models;
using U2_ProyectoBackend.Services;

namespace U2_ProyectoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenerosController : ControllerBase
    {
        private readonly IGeneroService _generoService;

        public GenerosController(IGeneroService generoService)
        {
            _generoService = generoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _generoService.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var genero = await _generoService.ObtenerPorId(id);
            if (genero == null) return NotFound("Género no encontrado");
            return Ok(genero);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Genero nuevoGenero)
        {
            var generoCreado = await _generoService.Crear(nuevoGenero);
            return Created("Genero creado", generoCreado);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, [FromBody] Genero generoActualizar)
        {
            var exito = await _generoService.Actualizar(id, generoActualizar);
            if (!exito) return NotFound("No se pudo actualizar el género");
            return Ok("Genero actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var exito = await _generoService.Eliminar(id);
            if (!exito) return NotFound("No se pudo eliminar el género. Revisa si hay contenidos usando este género.");
            return Ok("Genero eliminado correctamente");
        }
    }
}
