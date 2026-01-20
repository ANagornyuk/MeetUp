using Meetup.Business;
using MeetUp.Business.Interfaces;
using MeetUp.Business.Services;
using MeetUp.Infrastructure.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MeetUp.API.Controllers;

[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IUserService _userService;
    private readonly IConfiguration _configuration;
    private readonly MeetUpDbContext _context;

    public AuthController(
        TokenService tokenService,
        IUserService userService,
        IConfiguration configuration,
        MeetUpDbContext context)
    {
        _tokenService = tokenService;
        _userService = userService;
        _configuration = configuration;
        _context = context;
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
        var userCreds = _context.UserCredentials.FirstOrDefault(x => x.UserId == userId);
        if (userCreds == null) {
            return Unauthorized("Can't find user credentials");
        }
        if (PasswordHelper.VerifyPassword(userCreds.PasswordHash, password, _configuration["JWT:Salt"])) 
        {
            var tokenString = _tokenService.GenerateToken(user.Result, out DateTime expires);
            
            // Set up cookie with access token.
            HttpContext.Response.Cookies.Append("token", tokenString);
        
            return Ok(new
            {
        
                token = tokenString,
                refresh_token = _tokenService.CreateRefreshToken(),
                token_expires = expires,
            });
        }
        return Unauthorized("Invalid password");
        
    }
    
    [HttpGet("refresh")]
    public IActionResult RefreshToken(string refreshToken)
    {
        
        try
        { 
            var userCreds = _context.UserCredentials.FirstOrDefault(x => x.RefreshToken == refreshToken);
            if (userCreds == null) {
                return BadRequest("Can't find user with such refresh token");
            }

            var user = _userService.GetUser(userCreds.UserId);
            if (user == null)
            {
                return BadRequest("Can't find user with such refresh token");
            }
            
            // Generate new access token.
            string tokenString = _tokenService.GenerateToken(user.Result, out DateTime expires);
            // Set new expires date.
            userCreds.RefreshTokenExpires = expires;
            // Generate new refresh token.
            userCreds.RefreshToken = _tokenService.CreateRefreshToken();
            _context.SaveChanges();
            return Ok(new { token = tokenString, refreshToken = userCreds.RefreshToken, tokenExpires = expires, userId = user.Result.Id});
        }
        catch  (SecurityTokenException ex)
        { 
            return BadRequest(ex);
        }
        
    }
    
}
