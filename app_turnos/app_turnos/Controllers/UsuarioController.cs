
using app_turnos.DTOs.Usuario;
using app_turnos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace app_turnos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpGet("comercio/{id:guid}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> obtenerTodos(Guid id)
        {
            var usuariosComercio = await _service.ObtenerTodosAsync(id);

            return Ok(usuariosComercio);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ObtenerPorId(Guid id)
        {
            var cliente = await _service.ObtenerPorIdAsync(id);
            if (cliente is null)
            {
                return NotFound();
            }
            return Ok(cliente);
        }

        [HttpPost("comercio/{idComercio:guid}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Crear(Guid idComercio, [FromBody] UsuarioCrearDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var usuario = await _service.CrearAsync(idComercio, dto);
            if (usuario is null)
            {
                return NotFound();
            }

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = usuario.idUsuario },
                usuario
            );
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Actualizar(Guid id, [FromBody] UsuarioActualizarDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var usuario = await _service.ActualizarAsync(id, dto);
            if (usuario is null)
            {
                return NotFound();
            }
            return Ok(usuario);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var eliminado = await _service.EliminarAsync(id);
            if (!eliminado)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}
