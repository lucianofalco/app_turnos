using app_turnos.DTOs.Comercio;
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
    public class ComercioController : ApiControllerBase
    {
        private readonly IComercioService _service;
        public ComercioController(IComercioService service)
        {
            _service = service;
        }

        //[HttpGet]
       
        //public async Task<IActionResult> ObtenerTodos()
        //{
        //    var comercios = await _service.ObtenerTodosAsync();
        //    return Ok(comercios);
        //}

        [HttpGet("{id:guid}")]
        
        public async Task<IActionResult> Obtener(Guid id)
        {
            var comercio = await _service.ObtenerPorIdAsync(id);

            if (comercio is null)
            {
                return NotFound();
            }
                return Ok(comercio);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Crear([FromBody] ComercioCrearDto dto)
        {
            var comercio = await _service.CrearAsync(dto);
            return CreatedAtAction(nameof(Obtener), new { id = comercio.IdComercio }, comercio);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Actualizar(Guid id, [FromBody] ComercioActualizarDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var comercio = await _service.ActualizarAsync(id, dto);
            if (comercio is null)
            {
                return NotFound();
            }
            return Ok(comercio);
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
