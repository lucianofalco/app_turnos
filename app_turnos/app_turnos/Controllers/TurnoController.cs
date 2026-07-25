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

            var idUsuario = ObtenerIdUsuarioToken();
            var idComercio = ObtenerIdComercioToken();

            var turno = await _service.CrearTurnoAsync(idUsuario, idComercio, dto);

            return Ok(turno);
        }

        [HttpGet("{idTurno}")]
        public async Task<ActionResult<TurnoListadoDto?>> ObtenerTurnoPorId(Guid idTurno)
        {
            var idComercio = ObtenerIdComercioToken();
            var turno = await _service.ObtenerTurnoPorIdAsync(idTurno , idComercio);

            if (turno == null)
            {
                return NotFound();
            }

            return Ok(turno);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TurnoListadoDto>>> ObtenerTurnosPorComercioFecha([FromQuery] DateOnly fecha)
        {
            var idComercio = ObtenerIdComercioToken();
            var turnos = await _service.ObtenerTurnosPorComercioFechaAsync(idComercio, fecha);

            return Ok(turnos);
        }

        [HttpGet("cliente/{idCliente}")]
        public async Task<ActionResult<IEnumerable<TurnoListadoDto>>> ObtenerTurnosPorClienteFecha(Guid idCliente, [FromQuery] DateOnly fecha)
        {
            var idComercio = ObtenerIdComercioToken();
            var turnos = await _service.ObtenerTurnosPorClienteFechaAsync(idCliente, idComercio, fecha);

            return Ok(turnos);
        }

        [HttpPatch("{idTurno}/estado")]
        public async Task<IActionResult> CambiarEstadoTurno(Guid idTurno ,TurnoCambiarEstadoDto dto)
        {
            var idComercio = ObtenerIdComercioToken();
            await _service.CambiarEstadoTurnoAsync(idTurno, idComercio, dto);

            return NoContent();
        }

        [HttpPatch("{idTurno}/reprogramar")]
        public async Task<IActionResult> ReprogramarTurno(Guid idTurno,TurnoReprogramarDto dto)
        {
            var idComercio = ObtenerIdComercioToken();
            await _service.ReprogramarTurnoAsync(idTurno, idComercio, dto);

            return NoContent();
        }

        [HttpDelete("{idTurno}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EliminarTurno(Guid idTurno)
        {
            var idComercio = ObtenerIdComercioToken();
            await _service.EliminarTurnoAsync(idTurno , idComercio);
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

        private Guid ObtenerIdUsuarioToken()
        {
          
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
            {
                throw new AppException("El token no contiene el usuario del token.");
            }

            return Guid.Parse(claim.Value);
        }
    }
}
