using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace AuthService.Service;

public class CreateTokenOptions
{
    public Dictionary<string, string> Claims { get; set; } = new();
}

public class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    public string CreateToken(CreateTokenOptions options)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["JWT_KEY"]!));
        
        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        var claims = options.Claims.Select(claim =>
            new Claim(claim.Key, claim.Value));

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
    
}
