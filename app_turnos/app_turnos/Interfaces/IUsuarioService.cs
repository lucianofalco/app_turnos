using app_turnos.DTOs.Recurso;
using app_turnos.DTOs.Usuario;

namespace app_turnos.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioListadoDto>> ObtenerTodosAsync(Guid idComercio);

        Task<UsuarioListadoDto?> CrearAsync(Guid idComercio, UsuarioCrearDto dto);

        Task<UsuarioListadoDto?> ObtenerPorIdAsync(Guid idUsuario , Guid idComercio);

        Task<UsuarioListadoDto?> ActualizarAsync(Guid idUsuario, Guid idComercio, UsuarioActualizarDto dto);
        Task<bool> EliminarAsync(Guid idUsuario, Guid idComercio);

    }
}
