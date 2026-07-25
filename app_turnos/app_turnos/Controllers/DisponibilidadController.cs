using app_turnos.Exceptions;
using app_turnos.Interfaces;
using app_turnos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace app_turnos.Controllers
{
    //GET /api/Disponibilidad/recurso/{idRecurso}?fecha=2026-07-20
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador,Empleado")]
    public class DisponibilidadController : ApiControllerBase
    {
        private readonly IDisponibilidadService _service;

        public DisponibilidadController(IDisponibilidadService service)
        {
            _service = service;
        }

        [HttpGet("recurso/{idRecurso:guid}")]
        public async Task<IActionResult> ObtenerDisponibilidad(Guid idRecurso, [FromQuery] DateOnly fecha)
        {
            var disponibilidad = await _service.ObtenerDisponibilidadAsync(idRecurso, IdComercio, fecha);

            return Ok(disponibilidad);
        }

    }


}
