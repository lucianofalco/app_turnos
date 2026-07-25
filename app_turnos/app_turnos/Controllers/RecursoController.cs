using app_turnos.Controllers;
using app_turnos.DTOs.Comercio;
using app_turnos.DTOs.Recurso;
using app_turnos.Exceptions;
using app_turnos.Interfaces;
using app_turnos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace app_turnos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador,Empleado")]
    public class RecursoController : ApiControllerBase
    {
        private readonly IRecursoService _service;

        public RecursoController(IRecursoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> obtenerTodos()
        {
            var recursosComercio = await _service.ObtenerTodosAsync(IdComercio);

            return Ok(recursosComercio);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Crear([FromBody] RecursoCrearDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var recurso = await _service.CrearAsync(IdComercio, dto);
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
            var recurso = await _service.ObtenerPorIdAsync(id, IdComercio);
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
            var recurso = await _service.ActualizarAsync(id, IdComercio, dto);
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
            var eliminado = await _service.EliminarAsync(id, IdComercio);
            if (!eliminado)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}


