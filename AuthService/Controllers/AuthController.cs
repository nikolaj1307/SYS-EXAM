using AuthService.Service;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(IJwtTokenService jwtTokenService) : ControllerBase
{
    [HttpPost]
    public IActionResult Dispense([FromBody] CreateTokenOptions options)
    {
        var token = jwtTokenService.CreateToken(options);
        return Ok(token);
    }
}