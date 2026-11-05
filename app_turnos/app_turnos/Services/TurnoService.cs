using app_turnos.Data;
using app_turnos.DTOs.Turno;
using app_turnos.Enums;
using app_turnos.Exceptions;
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

        public async Task CambiarEstadoTurnoAsync(Guid idTurno, Guid idComercio, TurnoCambiarEstadoDto dto)
        {
            var turno = await _context.Turnos
                .Include(t => t.IdRecursoNavigation)
                .ThenInclude(r => r.IdComercioNavigation)
                .FirstOrDefaultAsync(t => t.IdTurno == idTurno && t.IdRecursoNavigation.IdComercio == idComercio);


            if (turno == null)
            {
                throw new AppException("El turno no existe.");
            }

            dto.EstadoTurno = dto.EstadoTurno.Trim();
            if (!Enum.TryParse<EstadoTurno>(
                dto.EstadoTurno,
                true,
                out var nuevoEstado))
            {
                throw new AppException("Estado de turno inválido.");
            }
            turno.EstadoTurno = nuevoEstado.ToString();
            await _context.SaveChangesAsync();
        }

        public async Task<TurnoListadoDto> CrearTurnoAsync(Guid idUsuario, Guid idComercio, TurnoCrearDto dto)
        {
            var recurso = await _context.Recursos
                .Include(r => r.IdComercioNavigation)
                .FirstOrDefaultAsync(r => r.IdRecurso == dto.IdRecurso && r.IdComercioNavigation.IdComercio == idComercio);

            if (recurso == null)
            {
                throw new AppException("El recurso no existe.");
            }

            if (recurso.EstaActivo == false)
            {
                throw new AppException("El recurso no está activo.");
            }

            var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c =>
                c.IdCliente == dto.IdCliente &&
                c.IdComercio == recurso.IdComercio);

            if (cliente == null)
            {
                throw new AppException("El cliente no existe.");
            }

            var fechaHoraInicio = dto.FechaHoraInicio;
            var fechaHoraFin = fechaHoraInicio.AddMinutes(recurso.DuracionTurnoMinutos);

            ValidarHorarioComercio(recurso, fechaHoraInicio);

            await ValidarSuperposicionAsync(
                dto.IdRecurso,
                fechaHoraInicio,
                fechaHoraFin);

            var turno = new Turno
            {
                IdRecurso = dto.IdRecurso,
                IdCliente = dto.IdCliente,
                IdUsuarioCreador = idUsuario,

                FechaInicio = fechaHoraInicio,
                FechaFin = fechaHoraFin,

                PrecioTurno = recurso.PrecioBase,

                EstadoTurno = EstadoTurno.Confirmado.ToString()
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

        public async Task<TurnoListadoDto?> ObtenerTurnoPorIdAsync(Guid idTurno, Guid idComercio)
        {
            var turno = await _context.Turnos
                .Where(t => t.IdTurno == idTurno && t.IdRecursoNavigation.IdComercio == idComercio)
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

        public async Task<IEnumerable<TurnoListadoDto>> ObtenerTurnosPorClienteFechaAsync(Guid idCliente, Guid idComercio, DateOnly fecha)
        {
            var inicioDia = fecha.ToDateTime(TimeOnly.MinValue);
            var finDia = inicioDia.AddDays(1);

            var turnos = await _context.Turnos
                .Where(t =>
                    t.IdCliente == idCliente &&
                    t.IdRecursoNavigation.IdComercio == idComercio &&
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

            var turnos = await _context.Turnos.Where(t =>
                t.IdRecursoNavigation.IdComercio == idComercio &&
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

        private void ValidarHorarioComercio(Recurso recurso,DateTime fechaHoraInicio)
        {
            var fechaHoraFin = fechaHoraInicio.AddMinutes(recurso.DuracionTurnoMinutos);

            var comercio = recurso.IdComercioNavigation;

            var apertura = fechaHoraInicio.Date + comercio.HoraApertura.ToTimeSpan();
            var cierre = fechaHoraInicio.Date + comercio.HoraCierre.ToTimeSpan();

            if (cierre <= apertura)
            {
                cierre = cierre.AddDays(1);
            }

            if (fechaHoraInicio < apertura || fechaHoraFin > cierre)
            {
                throw new AppException("El turno está fuera del horario del comercio.");
            }
        }

        private async Task ValidarSuperposicionAsync(Guid idRecurso, DateTime fechaHoraInicio, DateTime fechaHoraFin,Guid? idTurnoIgnorar = null)
        {
            var turnoExistente = await _context.Turnos
            .AnyAsync(t =>
                t.IdRecurso == idRecurso &&
                t.IdTurno != idTurnoIgnorar &&
                t.FechaInicio < fechaHoraFin &&
                t.FechaFin > fechaHoraInicio);

            if (turnoExistente)
            {
                throw new AppException("Ya existe un turno en ese horario.");
            }
        }

        public async Task ReprogramarTurnoAsync(Guid idTurno, Guid idComercio, TurnoReprogramarDto dto)
        {
            var turno = await _context.Turnos
                .Include(t => t.IdRecursoNavigation)
                .ThenInclude(r => r.IdComercioNavigation)
                .FirstOrDefaultAsync(t => t.IdTurno == idTurno && t.IdRecursoNavigation.IdComercio == idComercio);

            if (turno == null)
            {
                throw new AppException("El turno no existe.");
            }

            if (turno.EstadoTurno == EstadoTurno.Cancelado.ToString())
            {
                throw new AppException("No se puede reprogramar un turno cancelado.");
            }

            if (turno.IdRecursoNavigation.EstaActivo==false)
            {
                throw new AppException("El recurso no está activo.");
            }


            var nuevaFechaInicio = dto.FechaHoraInicio;

            if (nuevaFechaInicio < DateTime.Now)
            {
                throw new AppException("No se puede reprogramar un turno en una fecha pasada.");
            }

            var nuevaFechaFin = nuevaFechaInicio.AddMinutes(
                turno.IdRecursoNavigation.DuracionTurnoMinutos);

            ValidarHorarioComercio(
                turno.IdRecursoNavigation,
                nuevaFechaInicio);

            await ValidarSuperposicionAsync(
                turno.IdRecurso,
                nuevaFechaInicio,
                nuevaFechaFin,
                turno.IdTurno);

            turno.FechaInicio = nuevaFechaInicio;
            turno.FechaFin = nuevaFechaFin;

            await _context.SaveChangesAsync();
        }

        public async Task EliminarTurnoAsync(Guid idTurno, Guid idComercio)
        {
            var turno = await _context.Turnos
                .Include(t => t.IdRecursoNavigation)
                .ThenInclude(r => r.IdComercioNavigation)
                .FirstOrDefaultAsync(t => t.IdTurno == idTurno && t.IdRecursoNavigation.IdComercio == idComercio);


            if (turno == null)
            {
                throw new AppException("El turno no existe.");
            }

            try
            {
                _context.Turnos.Remove(turno);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new AppException("No se puede eliminar el turno porque tiene información relacionada.");
            }


        }
    }
}
