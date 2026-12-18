using Microsoft.AspNetCore.Authentication;

namespace AuthService.Service;

public interface IJwtTokenService
{
    string CreateToken(CreateTokenOptions options);
}