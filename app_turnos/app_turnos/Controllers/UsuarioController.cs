
using app_turnos.DTOs.Usuario;
using app_turnos.Exceptions;
using app_turnos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace app_turnos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpGet]
    
        public async Task<IActionResult> obtenerTodos()
        {
            var idComercio = ObtenerIdComercioToken();
            var usuariosComercio = await _service.ObtenerTodosAsync(idComercio);

            return Ok(usuariosComercio);
        }

        [HttpGet("{id:guid}")]
        
        public async Task<IActionResult> ObtenerPorId(Guid id)
        {
            var idComercio = ObtenerIdComercioToken();
            var cliente = await _service.ObtenerPorIdAsync(id, idComercio);
            if (cliente is null)
            {
                return NotFound();
            }
            return Ok(cliente);
        }

        [HttpPost]
  
        public async Task<IActionResult> Crear([FromBody] UsuarioCrearDto dto)
        {
            var idComercio = ObtenerIdComercioToken();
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
        
        public async Task<IActionResult> Actualizar(Guid id, [FromBody] UsuarioActualizarDto dto)
        {
            var idComercio = ObtenerIdComercioToken();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var usuario = await _service.ActualizarAsync(id, idComercio, dto);
            if (usuario is null)
            {
                return NotFound();
            }
            return Ok(usuario);
        }

        [HttpDelete("{id:guid}")]
        
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var idComercio = ObtenerIdComercioToken();
            var eliminado = await _service.EliminarAsync(id, idComercio);
            if (!eliminado)
            {
                return NotFound();
            }
            return NoContent();
        }

        private Guid ObtenerIdComercioToken()
        {
            var claim = User.FindFirst("IdComercio");

            if (claim == null)
            {
                throw new AppException("El token no contiene el comercio del usuario.");
            }

            return Guid.Parse(claim.Value);
        }

    }
}
