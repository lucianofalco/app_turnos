using app_turnos.Data;
using app_turnos.DTOs.Disponibilidad;
using app_turnos.Interfaces;
using app_turnos.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace app_turnos.Services
{
    public class DisponibilidadService : IDisponibilidadService
    {
        private readonly ApplicationDbContext _context;

        public DisponibilidadService (ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DisponibilidadDto>> ObtenerDisponibilidadAsync(Guid idRecurso, DateOnly fecha)
        {
            // Buscar recurso
            var recurso = await _context.Recursos
                .Include(r => r.IdComercioNavigation)
                .FirstOrDefaultAsync(r => r.IdRecurso == idRecurso);


            if (recurso == null || recurso.EstaActivo != true)
            {
                return Enumerable.Empty<DisponibilidadDto>();
            }


            // Horario de apertura y cierre del comercio
            var horaActual = fecha.ToDateTime(recurso.IdComercioNavigation.HoraApertura);
            var horaCierre = fecha.ToDateTime(recurso.IdComercioNavigation.HoraCierre);


            // Traer turnos existentes del recurso para ese día

            var turnos = await _context.Turnos
            .Where(t =>
                t.IdRecurso == idRecurso &&
                t.FechaInicio < horaActual &&
                t.FechaFin > horaCierre)
    .       ToListAsync();

            var disponibilidad = new List<DisponibilidadDto>();


            var duracion = TimeSpan.FromMinutes(recurso.DuracionTurnoMinutos);


            while (horaActual + duracion <= horaCierre)
            {
                var fechaFinTurno = horaActual.Add(duracion);


                var turnoOcupado = turnos.Any(t =>
                    t.FechaInicio < fechaFinTurno &&
                    t.FechaFin > horaActual);


                disponibilidad.Add(new DisponibilidadDto
                {
                    FechaInicio = horaActual,
                    FechaFin = fechaFinTurno,
                    Disponible = !turnoOcupado
                });


                horaActual = fechaFinTurno;
            }


            return disponibilidad;
        }
    }
}
