namespace app_turnos.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;

        public Guid IdUsuario { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public Guid IdComercio { get; set; }
    }
}
