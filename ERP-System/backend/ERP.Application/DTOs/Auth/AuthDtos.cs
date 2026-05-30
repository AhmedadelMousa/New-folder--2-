using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Auth;

public record LoginDto(string Email, string Password);

public record RegisterDto(
    string Username,
    string Email,
    string Password,
    string FullName,
    UserRole Role
);

public record AuthResponseDto(
    int UserId,
    string Username,
    string Email,
    string FullName,
    string Role,
    string Token,
    string RefreshToken,
    DateTime TokenExpiry
);

public record RefreshTokenDto(string Token, string RefreshToken);

public record ChangePasswordDto(string CurrentPassword, string NewPassword);

public record UserDto(
    int Id,
    string Username,
    string Email,
    string FullName,
    string Role,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? LastLoginAt
);
