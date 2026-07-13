using app_turnos.DTOs.Comercio;
using app_turnos.Models;

namespace app_turnos.Interfaces
{
    public interface IComercioService
    {
        Task<IEnumerable<ComercioListadoDto>> ObtenerTodosAsync();

        Task<ComercioListadoDto?> ObtenerPorIdAsync(Guid id);

        Task<ComercioListadoDto> CrearAsync(ComercioCrearDto dto);

        Task<ComercioListadoDto?> ActualizarAsync(Guid id, ComercioActualizarDto dto);

        Task<bool> EliminarAsync(Guid id);
    }
}


