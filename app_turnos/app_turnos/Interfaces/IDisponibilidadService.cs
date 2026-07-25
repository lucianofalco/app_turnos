using app_turnos.DTOs.Disponibilidad;

namespace app_turnos.Interfaces
{
    public interface IDisponibilidadService
    {
        Task<IEnumerable<DisponibilidadDto>> ObtenerDisponibilidadAsync(Guid idRecurso,Guid idComercio, DateOnly fecha);
    }
}
