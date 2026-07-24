using app_turnos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using app_turnos.DTOs.Turno;
using Microsoft.AspNetCore.Authorization;

namespace app_turnos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador,Empleado")]

    public class TurnoController : ControllerBase
    {
        private readonly ITurnoService _service;

        public TurnoController(ITurnoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<TurnoListadoDto>> CrearTurno(TurnoCrearDto dto)
        {
            var idUsuario = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idUsuario))
            {
                return Unauthorized();
            }

            var turno = await _service.CrearTurnoAsync(Guid.Parse(idUsuario),dto);

            return Ok(turno);
        }

        [HttpGet("{idTurno}")]
        public async Task<ActionResult<TurnoListadoDto?>> ObtenerTurnoPorId(Guid idTurno)
        {
            var turno = await _service.ObtenerTurnoPorIdAsync(idTurno);

            if (turno == null)
            {
                return NotFound();
            }

            return Ok(turno);
        }

        [HttpGet("comercio/{idComercio}")]
        public async Task<ActionResult<IEnumerable<TurnoListadoDto>>> ObtenerTurnosPorComercioFecha(Guid idComercio, [FromQuery] DateOnly fecha)
        {
            var turnos = await _service.ObtenerTurnosPorComercioFechaAsync(idComercio, fecha);

            return Ok(turnos);
        }

        [HttpGet("cliente/{idCliente}")]
        public async Task<ActionResult<IEnumerable<TurnoListadoDto>>> ObtenerTurnosPorClienteFecha(Guid idCliente, [FromQuery] DateOnly fecha)
        {
            var turnos = await _service.ObtenerTurnosPorClienteFechaAsync(idCliente, fecha);

            return Ok(turnos);
        }

        [HttpPatch("{idTurno}/estado")]
        public async Task<IActionResult> CambiarEstadoTurno(Guid idTurno, TurnoCambiarEstadoDto dto)
        {
            await _service.CambiarEstadoTurnoAsync(idTurno, dto);

            return NoContent();
        }

        [HttpPatch("{idTurno}/reprogramar")]
        public async Task<IActionResult> ReprogramarTurno(Guid idTurno, TurnoReprogramarDto dto)
        {
            await _service.ReprogramarTurnoAsync(idTurno, dto);

            return NoContent();
        }

        [HttpDelete("{idTurno}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EliminarTurno(Guid idTurno)
        {
            await _service.EliminarTurnoAsync(idTurno);
            return NoContent();
        }
    }
}
