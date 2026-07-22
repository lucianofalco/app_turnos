using app_turnos.Data;
using app_turnos.DTOs.Turno;
using app_turnos.Interfaces;
using app_turnos.Models;
using Microsoft.EntityFrameworkCore;

namespace app_turnos.Services
{
    public class TurnoService : ITurnoService
    {
        private readonly ApplicationDbContext _context;

        public TurnoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CambiarEstadoTurnoAsync(Guid idTurno, TurnoCambiarEstadoDto dto)
        {
            var turno = await _context.Turnos
                .FirstOrDefaultAsync(t => t.IdTurno == idTurno);

            if (turno == null)
            {
                throw new Exception("El turno no existe.");
            }

            var estadosValidos = new[]
            {
                "Pendiente",
                "Confirmado",
                "Cancelado",
                "Finalizado"
            };

            if (!estadosValidos.Contains(dto.EstadoTurno))
            {
                throw new Exception("Estado de turno inválido.");
            }

            turno.EstadoTurno = dto.EstadoTurno;

            await _context.SaveChangesAsync();
        }

        public async Task<TurnoListadoDto> CrearTurnoAsync(TurnoCrearDto dto)
        {
            var recurso = await _context.Recursos
            .Include(r => r.IdComercioNavigation)
            .FirstOrDefaultAsync(r => r.IdRecurso == dto.IdRecurso);

            if (recurso == null)
            {
                throw new Exception("El recurso no existe.");
            }
            
            if (recurso.EstaActivo == false)
            {
                throw new Exception("El recurso no está activo.");
            }

            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.IdCliente == dto.IdCliente);

            if (cliente == null)
            {
                throw new Exception("El cliente no existe.");
            }

            var fechaHoraInicio = dto.FechaHoraInicio;

            var fechaHoraFin = fechaHoraInicio.AddMinutes(recurso.DuracionTurnoMinutos);

            var comercio = recurso.IdComercioNavigation;

            var apertura = dto.FechaHoraInicio.Date + comercio.HoraApertura.ToTimeSpan();
            var cierre = dto.FechaHoraInicio.Date + comercio.HoraCierre.ToTimeSpan();

            if (cierre <= apertura)
            {
                cierre = cierre.AddDays(1);
            }

            if (fechaHoraInicio < apertura || fechaHoraFin > cierre)
            {
                throw new Exception("El turno está fuera del horario del comercio.");
            }

            var turnoExistente = await _context.Turnos
            .AnyAsync(t =>
                t.IdRecurso == dto.IdRecurso &&
                t.FechaInicio < fechaHoraFin &&
                t.FechaFin > fechaHoraInicio);

            if (turnoExistente)
            {
                throw new InvalidOperationException("Ya existe un turno en ese horario.");
            }

            var turno = new Turno
            {
                IdRecurso = dto.IdRecurso,
                IdCliente = dto.IdCliente,
                IdUsuarioCreador = dto.IdUsuarioCreador,

                FechaInicio = fechaHoraInicio,
                FechaFin = fechaHoraFin,

                PrecioTurno = recurso.PrecioBase,

                EstadoTurno = "Confirmado"
            };

            _context.Turnos.Add(turno);

            await _context.SaveChangesAsync();

            return new TurnoListadoDto
            {
                IdTurno = turno.IdTurno,
                IdRecurso = turno.IdRecurso,
                IdCliente = turno.IdCliente,
                FechaInicio = turno.FechaInicio,
                FechaFin = turno.FechaFin,
                EstadoTurno = turno.EstadoTurno,
                PrecioTurno = turno.PrecioTurno
            };

        }

        public async Task<TurnoListadoDto?> ObtenerTurnoPorIdAsync(Guid idTurno)
        {
            var turno = await _context.Turnos
                .Where(t => t.IdTurno == idTurno)
                .Select(t => new TurnoListadoDto
                {
                    IdTurno = t.IdTurno,
                    IdRecurso = t.IdRecurso,
                    IdCliente = t.IdCliente,
                    FechaInicio = t.FechaInicio,
                    FechaFin = t.FechaFin,
                    EstadoTurno = t.EstadoTurno,
                    PrecioTurno = t.PrecioTurno
                })
                .FirstOrDefaultAsync();
            return turno;
        }

        public async Task<IEnumerable<TurnoListadoDto>> ObtenerTurnosPorClienteFechaAsync(Guid idCliente, DateOnly fecha)
        {
            var inicioDia = fecha.ToDateTime(TimeOnly.MinValue);
            var finDia = inicioDia.AddDays(1);

            var turnos = await _context.Turnos
                .Where(t =>
                    t.IdCliente == idCliente &&
                    t.FechaInicio >= inicioDia &&
                    t.FechaInicio < finDia)
                .Select(t => new TurnoListadoDto
                {
                    IdTurno = t.IdTurno,
                    IdRecurso = t.IdRecurso,
                    IdCliente = t.IdCliente,
                    FechaInicio = t.FechaInicio,
                    FechaFin = t.FechaFin,
                    EstadoTurno = t.EstadoTurno,
                    PrecioTurno = t.PrecioTurno
                })
                .OrderBy(t => t.FechaInicio)
                .ToListAsync();
            return turnos;
        }

        public async Task<IEnumerable<TurnoListadoDto>> ObtenerTurnosPorComercioFechaAsync(Guid idComercio, DateOnly fecha)
        {
            var inicioDia = fecha.ToDateTime(TimeOnly.MinValue);

            var finDia = inicioDia.AddDays(1);

            var turnos = await _context.Turnos
            .Where(t =>
                t.IdRecursoNavigation.IdComercio == idComercio &&
                t.FechaInicio >= inicioDia &&
                t.FechaInicio < finDia).Select(t => new TurnoListadoDto
                {
                    IdTurno = t.IdTurno,
                    IdRecurso = t.IdRecurso,
                    IdCliente = t.IdCliente,
                    FechaInicio = t.FechaInicio,
                    FechaFin = t.FechaFin,
                    EstadoTurno = t.EstadoTurno,
                    PrecioTurno = t.PrecioTurno
                })
            .OrderBy(t => t.FechaInicio).ToListAsync();

            return turnos;
        }
    }
}
