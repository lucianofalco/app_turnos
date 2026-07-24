using app_turnos.Controllers;
using app_turnos.DTOs.Comercio;
using app_turnos.DTOs.Recurso;
using app_turnos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace app_turnos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecursoController : ControllerBase
    {
        private readonly IRecursoService _service;

        public RecursoController(IRecursoService service)
        {
            _service = service;
        }

        [HttpGet("comercio/{id:guid}")]
        [Authorize(Roles = "Administrador,Empleado")]
        public async Task<IActionResult> obtenerTodos(Guid id)
        {
            var recursosComercio = await _service.ObtenerTodosAsync(id);

            return Ok(recursosComercio);
        }

        [HttpPost("comercio/{idComercio:guid}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Crear(Guid idComercio, [FromBody] RecursoCrearDto dto)
        {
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
        [Authorize(Roles = "Administrador,Empleado")]
        public async Task<IActionResult> ObtenerPorId(Guid id)
        {
            var recurso = await _service.ObtenerPorIdAsync(id);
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
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var recurso = await _service.ActualizarAsync(id, dto);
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
            var eliminado = await _service.EliminarAsync(id);
            if (!eliminado)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}


