using app_turnos.DTOs.Cliente;
using app_turnos.DTOs.Recurso;
using app_turnos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace app_turnos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _service;

        public ClienteController(IClienteService service)
        {
            _service = service;
        }

        [HttpGet("comercio/{id:guid}")]
        [Authorize(Roles = "Administrador,Empleado")]
        public async Task<IActionResult> obtenerTodos(Guid id)
        {
            var clientesComercio = await _service.ObtenerTodosAsync(id);

            return Ok(clientesComercio);
        }

        [HttpPost("comercio/{idComercio:guid}")]
        [Authorize(Roles = "Administrador,Empleado")]
        public async Task<IActionResult> Crear(Guid idComercio, [FromBody] ClienteCrearDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var cliente = await _service.CrearAsync(idComercio, dto);
            if (cliente is null)
            {
                return NotFound();
            }

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = cliente.IdCliente },
                cliente
            );
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Administrador,Empleado")]
        public async Task<IActionResult> ObtenerPorId(Guid id)
        {
            var cliente = await _service.ObtenerPorIdAsync(id);
            if (cliente is null)
            {
                return NotFound();
            }
            return Ok(cliente);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Administrador,Empleado")]
        public async Task<IActionResult> Actualizar(Guid id, [FromBody] ClienteActualizarDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var cliente = await _service.ActualizarAsync(id, dto);
            if (cliente is null)
            {
                return NotFound();
            }
            return Ok(cliente);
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

