using System.IdentityModel.Tokens.Jwt;
using Meetup.Business;
using MeetUp.Business.Interfaces;
using MeetUp.Business.Services;
using MeetUp.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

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
    
    
    [HttpGet("login")]
    public IActionResult Login(string? username, string? password)
    {
        // Move to service.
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
                refresh_token = _tokenService.CreateRefreshToken(),
                token_expires = expires,
            });
        }
        return Unauthorized("Invalid password");


        // Generate token.
        // Update user refresh token.
        // Return Authorized - unauthorized.
        
        
    }
    
    [HttpGet("refresh")]
    public IActionResult RefreshToken(string refreshToken)
    {
        
        try
        { 
            var userCreds = _userCredentialsContext.UserCredentials.FirstOrDefault(x => x.RefreshToken == refreshToken);
            if (userCreds == null) {
                return BadRequest("Can't find user with such refresh token");
            }

            var user = _userService.GetUser(userCreds.UserId);
            if (user == null)
            {
                return BadRequest("Can't find user with such refresh token");
            }
            
            // Generate new access token.
            string tokenString = _tokenService.GenerateToken(user.Result.Name, out DateTime expires);
            // Set new expires date.
            userCreds.RefreshTokenExpires = expires;
            // Generate new refresh token.
            userCreds.RefreshToken = _tokenService.CreateRefreshToken();
            _userCredentialsContext.SaveChanges();
            return Ok(new { token = tokenString, refreshToken = userCreds.RefreshToken, tokenExpires = expires, userId = user.Result.Id});
        }
        catch  (SecurityTokenException ex)
        { 
            return BadRequest(ex);
        }
        
    }
    
}
