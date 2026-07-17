using System.ComponentModel.DataAnnotations;

namespace app_turnos.DTOs.Cliente
{
    public class ClienteCrearDto
    {
        [StringLength(150)]
        public string? NombreCliente { get; set; }
        [Phone]
        public string Telefono { get; set; } = null!;
    }
}
