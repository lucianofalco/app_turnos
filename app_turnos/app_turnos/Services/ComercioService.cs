using app_turnos.Data;
using app_turnos.DTOs.Comercio;
using app_turnos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace app_turnos.Services
{
    public class ComercioService : IComercioService
    {
        private readonly ApplicationDbContext _context;

        public ComercioService(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<IEnumerable<ComercioListadoDto>> ObtenerTodosAsync()
        {
            var comercios =await _context.Comercio.
            Select(c => new ComercioListadoDto
            {
                IdComercio = c.IdComercio,
                Comercio = c.Comercio1,
                TelefonoWhatsapp = c.TelefonoWhatsapp
            }).ToListAsync();

            return comercios;
        }
    }
}
