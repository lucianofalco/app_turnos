using System.ComponentModel.DataAnnotations;

namespace app_turnos.DTOs.Usuario
{
    public class UsuarioListadoDto
    {
        public Guid idUsuario { get; set;}
        public string NombreUsuario { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;
        
        public string rol { get; set; } = string.Empty;
    }
}


