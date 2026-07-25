using app_turnos.DTOs.Turno;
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

    public class TurnoController : ApiControllerBase
    {
        private readonly ITurnoService _service;

        public TurnoController(ITurnoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<TurnoListadoDto>> CrearTurno(TurnoCrearDto dto)
        {
            var turno = await _service.CrearTurnoAsync(IdUsuario, IdComercio, dto);

            return Ok(turno);
        }

        [HttpGet("{idTurno}")]
        public async Task<ActionResult<TurnoListadoDto?>> ObtenerTurnoPorId(Guid idTurno)
        {
            var turno = await _service.ObtenerTurnoPorIdAsync(idTurno , IdComercio);

            if (turno == null)
            {
                return NotFound();
            }

            return Ok(turno);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TurnoListadoDto>>> ObtenerTurnosPorComercioFecha([FromQuery] DateOnly fecha)
        {
            var turnos = await _service.ObtenerTurnosPorComercioFechaAsync(IdComercio, fecha);

            return Ok(turnos);
        }

        [HttpGet("cliente/{idCliente}")]
        public async Task<ActionResult<IEnumerable<TurnoListadoDto>>> ObtenerTurnosPorClienteFecha(Guid idCliente, [FromQuery] DateOnly fecha)
        {
            var turnos = await _service.ObtenerTurnosPorClienteFechaAsync(idCliente, IdComercio, fecha);

            return Ok(turnos);
        }

        [HttpPatch("{idTurno}/estado")]
        public async Task<IActionResult> CambiarEstadoTurno(Guid idTurno ,TurnoCambiarEstadoDto dto)
        {
            await _service.CambiarEstadoTurnoAsync(idTurno, IdComercio, dto);

            return NoContent();
        }

        [HttpPatch("{idTurno}/reprogramar")]
        public async Task<IActionResult> ReprogramarTurno(Guid idTurno,TurnoReprogramarDto dto)
        {
            await _service.ReprogramarTurnoAsync(idTurno, IdComercio, dto);

            return NoContent();
        }

        [HttpDelete("{idTurno}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EliminarTurno(Guid idTurno)
        {
            await _service.EliminarTurnoAsync(idTurno , IdComercio);
            return NoContent();
        }

    }
}
