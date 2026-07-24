using app_turnos.DTOs.Turno;

namespace app_turnos.Interfaces
{
    public interface ITurnoService
    {
        Task<TurnoListadoDto> CrearTurnoAsync(TurnoCrearDto dto);

        Task<TurnoListadoDto?> ObtenerTurnoPorIdAsync(Guid idTurno);

        Task<IEnumerable<TurnoListadoDto>> ObtenerTurnosPorComercioFechaAsync(Guid idComercio, DateOnly fecha);

        Task<IEnumerable<TurnoListadoDto>> ObtenerTurnosPorClienteFechaAsync(Guid idCliente, DateOnly fecha);

        Task CambiarEstadoTurnoAsync(Guid idTurno, TurnoCambiarEstadoDto dto);

        Task ReprogramarTurnoAsync(Guid idTurno, TurnoReprogramarDto dto);

        Task<bool>  EliminarTurnoAsync(Guid idTurno);
    }
}
