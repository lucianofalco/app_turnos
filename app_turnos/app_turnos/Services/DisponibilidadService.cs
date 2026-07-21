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

            var entityType = _context.Model.FindEntityType(typeof(Turno));

            var fechaInicio = entityType!
                .FindProperty(nameof(Turno.FechaInicio));

            Console.WriteLine(fechaInicio!.GetColumnType());
            //buscar recurso;
            var recurso = await _context.Recurso
            .Include(r => r.IdComercioNavigation)
            .FirstOrDefaultAsync(r => r.IdRecurso == idRecurso);

            if (recurso == null || recurso.EstaActivo != true)
            {
                return Enumerable.Empty<DisponibilidadDto>();
            }

            //obtener comercio;
         
            var horaActual = fecha.ToDateTime(recurso.IdComercioNavigation.HoraApertura);
            var fechaFin = fecha.ToDateTime(recurso.IdComercioNavigation.HoraCierre);
            //traer los turnos del día.
            //var turnos = await _context.Turno
            //.Where(t =>
            //    t.IdRecurso == idRecurso &&
            //    t.FechaInicio >= horaActual &&
            //    t.FechaInicio <= fechaFin)
            //.ToListAsync();

            var inicio = DateTime.SpecifyKind(horaActual, DateTimeKind.Utc);
            var fin = DateTime.SpecifyKind(fechaFin, DateTimeKind.Utc);

            var turnos = await _context.Turno
                .Where(t =>
                    t.IdRecurso == idRecurso &&
                    t.FechaInicio >= inicio &&
                    t.FechaInicio <= fin)
                .ToListAsync();
            var disponibilidad = new List<DisponibilidadDto>();

            var horaCierre = fecha.ToDateTime(recurso.IdComercioNavigation.HoraCierre);

            var duracion = TimeSpan.FromMinutes(recurso.DuracionTurnoMinutos);

            while (horaActual + duracion <= horaCierre)
            {
                var fechaFinTurno = horaActual.Add(duracion);
                var turnoOcupado = turnos.Any(t =>
                    (t.FechaInicio < fechaFinTurno) && (t.FechaFin > horaActual));
                disponibilidad.Add(new DisponibilidadDto
                {
                    FechaInicio = horaActual,
                    FechaFin = fechaFinTurno,
                    Disponible = !turnoOcupado
                });
                horaActual = fechaFinTurno;
            }

            Console.WriteLine(horaActual.Kind);
            Console.WriteLine(fechaFin.Kind);

            return disponibilidad;

        }
    }
}
