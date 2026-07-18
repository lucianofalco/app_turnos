using System.ComponentModel.DataAnnotations;

namespace app_turnos.DTOs.Usuario
{
    public class UsuarioActualizarDto
    {
        [StringLength(100)]
        [Required]
        public string NombreUsuario { get; set; } = string.Empty;
        [StringLength(150)]
        [Required]
        [EmailAddress]

        public string Email { get; set; } = string.Empty;

        [StringLength(150)]
        [Required]
        public string Rol { get; set; } = string.Empty;
    }
}
