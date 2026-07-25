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

        public async Task<IEnumerable<DisponibilidadDto>> ObtenerDisponibilidadAsync(Guid idRecurso, Guid idComercio ,DateOnly fecha)
        {
            // Buscar recurso
            var recurso = await _context.Recursos
                .Include(r => r.IdComercioNavigation)
                .FirstOrDefaultAsync(r => r.IdRecurso == idRecurso && r.IdComercio == idComercio);


            if (recurso == null || recurso.EstaActivo != true)
            {
                return Enumerable.Empty<DisponibilidadDto>();
            }


            // Horario del comercio
            var inicio = fecha.ToDateTime(
                recurso.IdComercioNavigation.HoraApertura
            );

            var fin = fecha.ToDateTime(
                recurso.IdComercioNavigation.HoraCierre
            );


            // Si cierra después de medianoche
            if (fin <= inicio)
            {
                fin = fin.AddDays(1);
            }


            // Turnos existentes que interfieren con el horario del comercio
            var turnos = await _context.Turnos
                .Where(t =>
                    t.IdRecurso == idRecurso &&
                    t.EstadoTurno != "Cancelado" &&
                    t.FechaInicio < fin &&
                    t.FechaFin > inicio)
                .ToListAsync();


            var disponibilidad = new List<DisponibilidadDto>();


            var duracion = TimeSpan.FromMinutes(
                recurso.DuracionTurnoMinutos
            );


            while (inicio + duracion <= fin)
            {
                var fechaFinTurno = inicio.Add(duracion);


                var turnoOcupado = turnos.Any(t =>
                    t.FechaInicio < fechaFinTurno &&
                    t.FechaFin > inicio
                );


                disponibilidad.Add(new DisponibilidadDto
                {
                    FechaInicio = inicio,
                    FechaFin = fechaFinTurno,
                    Disponible = !turnoOcupado
                });


                inicio = fechaFinTurno;
            }


            return disponibilidad;
        }
    }
}
