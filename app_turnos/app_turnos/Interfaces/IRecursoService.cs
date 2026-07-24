using app_turnos.DTOs.Comercio;
using app_turnos.DTOs.Recurso;

namespace app_turnos.Interfaces
{
    public interface IRecursoService
    {
        Task<IEnumerable<RecursoListadoDto>> ObtenerTodosAsync(Guid idComercio);

        Task<RecursoListadoDto?> CrearAsync(Guid idComercio, RecursoCrearDto dto);

        Task<RecursoListadoDto?> ObtenerPorIdAsync(Guid idRecurso , Guid idComercio);

        Task<RecursoListadoDto?> ActualizarAsync(Guid id_recurso , Guid idComercio, RecursoActualizarDto dto);
        Task<bool> EliminarAsync(Guid id , Guid idComercio);
    }
}


