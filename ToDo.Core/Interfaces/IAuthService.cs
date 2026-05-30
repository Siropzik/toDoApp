using ToDo.Core.DTOs;

namespace ToDo.Core.Interfaces;

public interface IAuthService
{
    Task RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> RefreshAsync(TokenRequestDto dto);
    Task RevokeAsync(string refreshToken);
}