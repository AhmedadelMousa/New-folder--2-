using ERP.Application.DTOs.Auth;

namespace ERP.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
    Task RevokeTokenAsync(int userId);
    Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
    Task<List<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task UpdateUserStatusAsync(int id, bool isActive);
}
