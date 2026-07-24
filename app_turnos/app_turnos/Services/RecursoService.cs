using app_turnos.Data;
using app_turnos.DTOs.Recurso;
using app_turnos.Interfaces;
using app_turnos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace app_turnos.Services
{
    public class RecursoService : IRecursoService
    {
        private readonly ApplicationDbContext _context;

        public RecursoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RecursoListadoDto?> CrearAsync(Guid idComercio, RecursoCrearDto dto)
        {
            var existe = await _context.Comercios.AnyAsync(c => c.IdComercio == idComercio);

            if (!existe)
            {
                return null;
            }

            var recurso = new Recurso
            {
               IdComercio = idComercio,
               NombreRecurso = dto.NombreRecurso,
               TipoRecurso = dto.TipoRecurso,
               PrecioBase = dto.PrecioBase,
               DuracionTurnoMinutos = dto.DuracionTurnoMinutos,
                PorcentajeSena = dto.PorcentajeSena,
               EstaActivo = dto.EstaActivo
            };

            _context.Recursos.Add(recurso);
            await _context.SaveChangesAsync();

            return new RecursoListadoDto
            {
                IdRecurso = recurso.IdRecurso,
                NombreRecurso = recurso.NombreRecurso,
                TipoRecurso = recurso.TipoRecurso,
                DuracionTurnoMinutos = recurso.DuracionTurnoMinutos,
                PrecioBase = recurso.PrecioBase,
                EstaActivo = recurso.EstaActivo
            };
        }

        public async Task<IEnumerable<RecursoListadoDto>> ObtenerTodosAsync(Guid idComercio)
        {
            var recursos = await _context.Recursos
                .Where(r => r.IdComercio == idComercio)
                .Select(r => new RecursoListadoDto
                {
                    IdRecurso = r.IdRecurso,
                    NombreRecurso = r.NombreRecurso,
                    TipoRecurso = r.TipoRecurso,
                    DuracionTurnoMinutos = r.DuracionTurnoMinutos,
                    PrecioBase = r.PrecioBase,
                    EstaActivo = r.EstaActivo
                })
                .ToListAsync();

            return recursos;
        }

        public async Task<RecursoListadoDto?> ObtenerPorIdAsync(Guid idRecurso , Guid idComercio)
        {
            var recurso = await _context.Recursos
                .Where(r => r.IdRecurso == idRecurso && r.IdComercio == idComercio)
                .Select(r => new RecursoListadoDto
                {
                    IdRecurso = r.IdRecurso,
                    NombreRecurso = r.NombreRecurso,
                    TipoRecurso = r.TipoRecurso,
                    DuracionTurnoMinutos = r.DuracionTurnoMinutos,
                    PrecioBase = r.PrecioBase,
                    EstaActivo = r.EstaActivo
                })
                .FirstOrDefaultAsync();
            return recurso;
        }

        public async Task<RecursoListadoDto?> ActualizarAsync(Guid id_recurso, Guid id_Comercio ,RecursoActualizarDto dto)
        {
            var recurso = await _context.Recursos
                .Where(r => r.IdRecurso == id_recurso && r.IdComercio == id_Comercio)
                .FirstOrDefaultAsync();

            if (recurso == null)
            {
                return null;
            }

            recurso.NombreRecurso = dto.NombreRecurso;
            recurso.TipoRecurso = dto.TipoRecurso;
            recurso.PrecioBase = dto.PrecioBase;
            recurso.PorcentajeSena = dto.PorcentajeSena;
            recurso.DuracionTurnoMinutos = dto.DuracionTurnoMinutos;
            recurso.EstaActivo = dto.EstaActivo;

            await _context.SaveChangesAsync();

            var recursoDto = new RecursoListadoDto
            {
                IdRecurso = recurso.IdRecurso,
                NombreRecurso = recurso.NombreRecurso,
                TipoRecurso = recurso.TipoRecurso,
                DuracionTurnoMinutos = recurso.DuracionTurnoMinutos,
                PrecioBase = recurso.PrecioBase,
                EstaActivo = recurso.EstaActivo
            };

            return recursoDto;
        }

        public async Task<bool> EliminarAsync(Guid id , Guid idComercio)
        {
       
            var recurso = await _context.Recursos
                .Where(r => r.IdRecurso == id && r.IdComercio == idComercio)
                .FirstOrDefaultAsync();
            if (recurso == null)
            {
                return false;
            }

            try
            {
                _context.Recursos.Remove(recurso);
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
