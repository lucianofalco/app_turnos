using app_turnos.DTOs.Turno;

namespace app_turnos.Interfaces
{
    public interface ITurnoService
    {
        Task<TurnoListadoDto> CrearTurnoAsync(Guid idUsuario, Guid idComercio, TurnoCrearDto dto);
        Task<TurnoListadoDto?> ObtenerTurnoPorIdAsync(Guid idTurno, Guid idComercio);


        Task<IEnumerable<TurnoListadoDto>> ObtenerTurnosPorComercioFechaAsync(Guid idComercio, DateOnly fecha);

        Task<IEnumerable<TurnoListadoDto>> ObtenerTurnosPorClienteFechaAsync(Guid idCliente, Guid idComercio, DateOnly fecha);

        Task CambiarEstadoTurnoAsync(Guid idTurno, Guid idComercio ,TurnoCambiarEstadoDto dto);

        Task ReprogramarTurnoAsync(Guid idTurno, Guid idComercio, TurnoReprogramarDto dto);

        Task EliminarTurnoAsync(Guid idTurno , Guid idComercio);
    }
}
