using app_turnos.Controllers;
using app_turnos.DTOs.Comercio;
using app_turnos.DTOs.Recurso;
using app_turnos.Exceptions;
using app_turnos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace app_turnos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador,Empleado")]
    public class RecursoController : ControllerBase
    {
        private readonly IRecursoService _service;

        public RecursoController(IRecursoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> obtenerTodos()
        {
            var idComercio = ObtenerIdComercioToken();
            var recursosComercio = await _service.ObtenerTodosAsync(idComercio);

            return Ok(recursosComercio);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Crear([FromBody] RecursoCrearDto dto)
        {
            var idComercio = ObtenerIdComercioToken();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var recurso = await _service.CrearAsync(idComercio, dto);
            if (recurso is null)
            {
                return NotFound();
            }

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = recurso.IdRecurso },
                recurso
            );
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObtenerPorId(Guid id)
        {
            var idComercio = ObtenerIdComercioToken();
            var recurso = await _service.ObtenerPorIdAsync(id, idComercio);
            if (recurso is null)
            {
                return NotFound();
            }
            return Ok(recurso);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Actualizar(Guid id, [FromBody] RecursoActualizarDto dto)
        {
            var idComercio = ObtenerIdComercioToken();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var recurso = await _service.ActualizarAsync(id, idComercio, dto);
            if (recurso is null)
            {
                return NotFound();
            }
            return Ok(recurso);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Administrador")]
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


