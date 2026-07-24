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
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _service;

        public ClienteController(IClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        
        public async Task<IActionResult> obtenerTodos()
        {

            var idComercio = ObtenerIdComercioToken();

            var clientesComercio = await _service.ObtenerTodosAsync(idComercio);

            return Ok(clientesComercio);


        }

        [HttpPost]
       
        public async Task<IActionResult> Crear([FromBody] ClienteCrearDto dto)
        {
            var idComercio = ObtenerIdComercioToken();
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
       
        public async Task<IActionResult> ObtenerPorId(Guid id)
        {
            var idComercio = ObtenerIdComercioToken();
            var cliente = await _service.ObtenerPorIdAsync(id , idComercio);
            if (cliente is null)
            {
                return NotFound();
            }
            return Ok(cliente);
        }

        [HttpPut("{id:guid}")]
       
        public async Task<IActionResult> Actualizar(Guid id,[FromBody] ClienteActualizarDto dto)
        {
            var idComercio = ObtenerIdComercioToken();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var cliente = await _service.ActualizarAsync(id, idComercio, dto);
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

