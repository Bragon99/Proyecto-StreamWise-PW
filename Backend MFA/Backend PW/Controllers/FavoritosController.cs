using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using U2_ProyectoBackend.Models;
using U2_ProyectoBackend.Services;

namespace U2_ProyectoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoritosController : ControllerBase
    {
        private readonly IFavoritoService _favoritoService;

        public FavoritosController(IFavoritoService favoritoService)
        {
            _favoritoService = favoritoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _favoritoService.ObtenerTodos());
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<IActionResult> GetPorUsuario(int idUsuario)
        {
            var favoritos = await _favoritoService.ObtenerPorUsuario(idUsuario);
            return Ok(favoritos);
        }

        [HttpGet("usuario/{idUsuario}/contenido/{idContenido}")]
        public async Task<IActionResult> GetEspecifico(int idUsuario, int idContenido)
        {
            var favorito = await _favoritoService.ObtenerEspecifico(idUsuario, idContenido);

            if (favorito == null) return NotFound("Este contenido no está en los favoritos del usuario.");

            return Ok(favorito);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Favorito nuevoFavorito)
        {
            var exito = await _favoritoService.Agregar(nuevoFavorito);
            if (!exito) return BadRequest("No se pudo agregar a favoritos (quizá ya lo habías agregado).");

            return Ok("Agregado a favoritos correctamente");
        }

        [HttpDelete("usuario/{idUsuario}/contenido/{idContenido}")]
        public async Task<IActionResult> Delete(int idUsuario, int idContenido)
        {
            var exito = await _favoritoService.Eliminar(idUsuario, idContenido);
            if (!exito) return NotFound("No se encontró en tu lista de favoritos.");

            return Ok("Eliminado de favoritos correctamente");
        }
    }
}
