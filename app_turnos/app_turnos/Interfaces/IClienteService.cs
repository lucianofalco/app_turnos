using app_turnos.DTOs.Cliente;

namespace app_turnos.Interfaces
{
    public interface IClienteService
    {
        Task<IEnumerable<ClienteListadoDto>> ObtenerTodosAsync(Guid idComercio);

        Task<ClienteListadoDto?> ObtenerPorIdAsync(Guid idCliente, Guid idComercio);

        Task<ClienteListadoDto?> CrearAsync(Guid id_comercio, ClienteCrearDto dto);

        Task<ClienteListadoDto?> ActualizarAsync(Guid idCliente,Guid idComercio ,ClienteActualizarDto dto);

        Task<bool> EliminarAsync(Guid id, Guid idComercio);
    }
}
