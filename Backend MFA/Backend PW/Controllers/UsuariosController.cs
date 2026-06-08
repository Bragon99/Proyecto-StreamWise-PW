using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using U2_ProyectoBackend.Models;
using U2_ProyectoBackend.Services;

namespace U2_ProyectoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var usuarios = await _usuarioService.ObtenerTodos();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var usuario = await _usuarioService.ObtenerPorId(id);
            if (usuario == null) return NotFound("Usuario no encontrado");
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Usuario nuevoUsuario)
        {
            if (string.IsNullOrEmpty(nuevoUsuario.Correo))
                return BadRequest("El correo es obligatorio");

            var usuarioCreado = await _usuarioService.Crear(nuevoUsuario);
            return CreatedAtAction(nameof(Get), new { id = usuarioCreado.IdUsuario }, usuarioCreado);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            if (string.IsNullOrEmpty(loginRequest.Correo) || string.IsNullOrEmpty(loginRequest.Contrasena))
                return BadRequest(new { mensaje = "Correo y contraseña son obligatorios" });

            var usuario = await _usuarioService.Login(loginRequest.Correo, loginRequest.Contrasena);

            if (usuario == null)
                return Unauthorized(new { mensaje = "Correo o contraseña incorrectos" });

            return Ok(new
            {
                mensaje = "Inicio de sesión exitoso",
                usuario = new
                {
                    usuario.IdUsuario,
                    usuario.Nombre,
                    usuario.Correo,
                    usuario.FechaRegistro,
                    usuario.Rol  
                }
            });
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, [FromBody] Usuario usuarioActualizar)
        {
            var exito = await _usuarioService.Actualizar(id, usuarioActualizar);
            if (!exito) return NotFound("No se pudo actualizar el usuario");
            return Ok("Usuario actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var exito = await _usuarioService.Eliminar(id);
            if (!exito) return NotFound("No se pudo eliminar el usuario");
            return Ok("Usuario eliminado correctamente");
        }
    }

    public class LoginRequest
    {
        public string Correo { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }
}