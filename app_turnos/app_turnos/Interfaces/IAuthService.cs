using app_turnos.DTOs.Auth;

namespace app_turnos.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
    }
}
