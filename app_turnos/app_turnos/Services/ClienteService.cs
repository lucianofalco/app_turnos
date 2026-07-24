using app_turnos.Data;
using app_turnos.DTOs.Cliente;
using app_turnos.Interfaces;
using app_turnos.Models;
using Microsoft.EntityFrameworkCore;

namespace app_turnos.Services
{ 
    public class ClienteService : IClienteService
    {
        private readonly ApplicationDbContext _context;

        public ClienteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ClienteListadoDto?> ActualizarAsync(Guid idCliente, Guid idComercio, ClienteActualizarDto dto)
        {
            var cliente = await _context.Clientes
                .Where(c => c.IdCliente == idCliente && c.IdComercio == idComercio)
                .FirstOrDefaultAsync();

            if (cliente == null) {
                return null;
            }
            cliente.Telefono = dto.Telefono;
            cliente.NombreCliente = dto.NombreCliente;

            await _context.SaveChangesAsync();

            var clientedto = new ClienteListadoDto
            {
                IdCliente = cliente.IdCliente,
                nombreCliente = cliente.NombreCliente,
                telefono = dto.Telefono
            };

            return clientedto;
        }

        public async Task<ClienteListadoDto?> CrearAsync(Guid id_comercio, ClienteCrearDto dto)
        {
            var existe = await _context.Comercios.AnyAsync(c => c.IdComercio == id_comercio);

            if (!existe) 
            {
                return null;
            }

            var cliente = new Cliente
            {
                IdComercio = id_comercio,
                NombreCliente = dto.NombreCliente,
                Telefono = dto.Telefono
            };

            var telefonoExiste = await _context.Clientes.AnyAsync(c =>
            c.IdComercio == id_comercio &&
            c.Telefono == dto.Telefono);

            if (telefonoExiste)
            {
                return null;
            }


            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            
            var clientedto = new ClienteListadoDto
            {
                IdCliente = cliente.IdCliente,
                nombreCliente = cliente.NombreCliente,
                telefono = cliente.Telefono
            };

            return clientedto;
        }

        public async Task<bool> EliminarAsync(Guid id , Guid idComercio)
        {

            var cliente = await _context.Clientes
                .Where(c => c.IdCliente == id && c.IdComercio == idComercio)
                .FirstOrDefaultAsync();

            if (cliente == null)
            {
                return false;
            }

            try
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            }

            catch (DbUpdateException)
            {
                return false;
            }
            return true;
        }

        public async Task<ClienteListadoDto?> ObtenerPorIdAsync(Guid idCliente , Guid idComercio)
        {
            var cliente = await _context.Clientes
        .Where(c => c.IdCliente == idCliente &&
                    c.IdComercio == idComercio)
        .Select(c => new ClienteListadoDto
        {
            IdCliente = c.IdCliente,
            nombreCliente = c.NombreCliente,
            telefono = c.Telefono
        }   )
        .FirstOrDefaultAsync();

            return cliente;
        }

        public async Task<IEnumerable<ClienteListadoDto>> ObtenerTodosAsync(Guid idComercio)
        {
            var clientes = await _context.Clientes
                .Where(c => c.IdComercio == idComercio)
                .Select(c => new ClienteListadoDto
                {
                    IdCliente = c.IdCliente,
                    nombreCliente = c.NombreCliente,
                    telefono = c.Telefono 
                })
                .ToListAsync();

            return clientes;
        }
    }
}
