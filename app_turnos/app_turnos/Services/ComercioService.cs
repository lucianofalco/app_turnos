using app_turnos.Data;
using app_turnos.DTOs.Comercio;
using app_turnos.Interfaces;
using app_turnos.Models;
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
            var comercios = await _context.Comercios.
            Select(c => new ComercioListadoDto
            {
                IdComercio = c.IdComercio,
                Comercio = c.NombreComercio,
                TelefonoWhatsapp = c.TelefonoWhatsapp
            }).ToListAsync();

            return comercios;
        }

        public async Task<ComercioListadoDto?> ObtenerPorIdAsync(Guid id)
        {
            var comercio = await _context.Comercios
                .Where(c => c.IdComercio == id)
                .Select(c => new ComercioListadoDto
                {
                    IdComercio = c.IdComercio,
                    Comercio = c.NombreComercio,
                    TelefonoWhatsapp = c.TelefonoWhatsapp
                })
                .FirstOrDefaultAsync();
            return comercio;
        }

        public async Task<ComercioListadoDto> CrearAsync(ComercioCrearDto dto)
        {
            var comercio = new Comercio
            {
                NombreComercio = dto.Comercio,
                TelefonoWhatsapp = dto.TelefonoWhatsapp,
                HoraApertura = dto.HoraApertura,
                HoraCierre = dto.HoraCierre
            };

            _context.Comercios.Add(comercio);

            await _context.SaveChangesAsync();

            var comerciodto = new ComercioListadoDto
            {
                IdComercio = comercio.IdComercio,
                Comercio = comercio.NombreComercio,
                TelefonoWhatsapp = comercio.TelefonoWhatsapp
            };

            return comerciodto;
        }

        public async Task<ComercioListadoDto?> ActualizarAsync(Guid id, ComercioActualizarDto dto)
        {
            var comercio = await _context.Comercios.FindAsync(id); //busco el comercio por id
            if (comercio == null)
            {
                return null;
            }
            comercio.NombreComercio = dto.Comercio;
            comercio.TelefonoWhatsapp = dto.TelefonoWhatsapp;
            comercio.HoraApertura = dto.HoraApertura;
            comercio.HoraCierre = dto.HoraCierre;
            await _context.SaveChangesAsync();
            var comerciodto = new ComercioListadoDto
            {
                IdComercio = comercio.IdComercio,
                Comercio = comercio.NombreComercio,
                TelefonoWhatsapp = comercio.TelefonoWhatsapp
            };
            return comerciodto;
        }

        public async Task<bool> EliminarAsync(Guid id)
        {
            var comercio = await _context.Comercios.FindAsync(id);

            if (comercio == null)
            {
                return false;
            }

            try
            {
                _context.Comercios.Remove(comercio);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return false;
            }

            return true;
        }
    }
}
