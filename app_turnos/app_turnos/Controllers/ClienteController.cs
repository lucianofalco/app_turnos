using app_turnos.DTOs.Cliente;
using app_turnos.DTOs.Recurso;
using app_turnos.Exceptions;
using app_turnos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace app_turnos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador,Empleado")]
    public class ClienteController : ApiControllerBase
    {
        private readonly IClienteService _service;

        public ClienteController(IClienteService service)
        {
            _service = service;
        }

        [HttpGet]

        public async Task<IActionResult> obtenerTodos()
        {

            var clientesComercio = await _service.ObtenerTodosAsync(IdComercio);

            return Ok(clientesComercio);


        }

        [HttpPost]

        public async Task<IActionResult> Crear([FromBody] ClienteCrearDto dto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var cliente = await _service.CrearAsync(IdComercio, dto);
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

        public async Task<IActionResult> ObtenerPorId(Guid id)
        {
            var cliente = await _service.ObtenerPorIdAsync(id, IdComercio);
            if (cliente is null)
            {
                return NotFound();
            }
            return Ok(cliente);
        }

        [HttpPut("{id:guid}")]

        public async Task<IActionResult> Actualizar(Guid id, [FromBody] ClienteActualizarDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var cliente = await _service.ActualizarAsync(id, IdComercio, dto);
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
            var eliminado = await _service.EliminarAsync(id, IdComercio);
            if (!eliminado)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}

