using System.IdentityModel.Tokens.Jwt;
using MeetUp.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace MeetUp.API.Controllers;

[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;

    public AuthController(TokenService tokenService)
    {
        _tokenService = tokenService;
    }
    
    
    [HttpPost("login")]
    public IActionResult Login()//[FromBody] LoginModel model)
    {
        
        return Ok(new
        {
            token = _tokenService.GenerateToken("username"),
        });
        
    }
}
