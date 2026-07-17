using app_turnos.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app_turnos.DTOs.Cliente
{
    public class ClienteListadoDto
    {
        public Guid IdCliente { get; set; }
        [StringLength(150)]
        public string? nombreCliente { get; set; } = string.Empty;
        [Phone]
        public string telefono { get; set; } = string.Empty;
    }
}
