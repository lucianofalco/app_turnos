using app_turnos.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace app_turnos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HealthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            bool databaseOk = await _context.Database.CanConnectAsync();

            return Ok(new
            {
                status = "API funcionando",
                database = databaseOk,
                fecha = DateTime.UtcNow
            });
        }
    }
}
