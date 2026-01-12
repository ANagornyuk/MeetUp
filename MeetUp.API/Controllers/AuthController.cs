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
    public IActionResult Login(string? username, string? password)
    {
        // User service - login user.
        // Generate token.
        // Update user refresh token.
        // Return Authorized - unauthorized.
        var tokenString = _tokenService.GenerateToken("username", out DateTime expires);
        
        return Ok(new
        {
        
            token = tokenString,
            refresh_token = _tokenService.GetRefreshToken(),
            token_expires = expires,
        });
        
    }
}
