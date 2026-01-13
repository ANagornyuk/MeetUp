using System.IdentityModel.Tokens.Jwt;
using Meetup.Business;
using MeetUp.Business.Interfaces;
using MeetUp.Business.Services;
using MeetUp.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace MeetUp.API.Controllers;

[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IUserService _userService;
    private readonly UserCredentialsContext _userCredentialsContext;
    private readonly IConfiguration _configuration;

    public AuthController(
        TokenService tokenService,
        IUserService userService,
        UserCredentialsContext userCredentialsContext,
        IConfiguration configuration)
    {
        _tokenService = tokenService;
        _userService = userService;
        _userCredentialsContext = userCredentialsContext;
        _configuration = configuration;
    }
    
    
    [HttpPost("login")]
    public IActionResult Login(string? username, string? password)
    {
        // todo - move to service.
        // User service - login user.
        var user = _userService.GetUser(username);
        if (user.Result == null)
        {
            return Unauthorized("Invalid username");
        }
        long userId = user.Result.Id;
        var userCreds = _userCredentialsContext.UserCredentials.FirstOrDefault(x => x.UserId == userId);
        if (userCreds == null) {
            return Unauthorized("Can't find user credentials");
        }
        if (PasswordHelper.VerifyPassword(userCreds.PasswordHash, password, _configuration["JWT:Salt"])) 
        {
            var tokenString = _tokenService.GenerateToken(username, out DateTime expires);
        
            return Ok(new
            {
        
                token = tokenString,
                refresh_token = _tokenService.GetRefreshToken(),
                token_expires = expires,
            });
        }
        return Unauthorized("Invalid password");


        // Generate token.
        // Update user refresh token.
        // Return Authorized - unauthorized.
        
        
    }
}
