using System.ComponentModel.DataAnnotations;

namespace app_turnos.DTOs.Cliente
{
    public class ClienteActualizarDto
    {
        [StringLength(150)]
        public string? NombreCliente { get; set; }
        [Phone]
        public string Telefono { get; set; } = null!;
    }
}
