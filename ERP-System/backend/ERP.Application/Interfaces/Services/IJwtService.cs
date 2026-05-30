using ERP.Domain.Entities.Auth;

namespace ERP.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateToken(User user);
    string GenerateRefreshToken();
    int? ValidateTokenAndGetUserId(string token);
    bool ValidateRefreshToken(string token);
}
