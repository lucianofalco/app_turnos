using app_turnos.DTOs.Comercio;

namespace app_turnos.Interfaces
{
    public interface IComercioService
    {
        Task<IEnumerable<ComercioListadoDto>> ObtenerTodosAsync();
    }
}


