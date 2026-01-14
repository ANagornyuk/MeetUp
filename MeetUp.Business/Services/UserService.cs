using Meetup.Business;
using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using MeetUp.Core.Models;
using MeetUp.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Business.Services;

public class UserService :  IUserService
{
    
    private readonly UserContext _userContext;
    private readonly UserCredentialsContext _userCredentialsContext;
    private readonly IConfiguration _configuration;
    private readonly TokenService _tokenService;

    public UserService(
        UserContext userContext,
        UserCredentialsContext userCredentialsContext,
        IConfiguration configuration,
        TokenService tokenService
        )
    {
        _userContext = userContext;
        _userCredentialsContext = userCredentialsContext;
        _configuration = configuration;
        _tokenService = tokenService;
    }
    
    // Create new User.
    public async Task<object> CreateUser(LoginModel model)
    {
        User user = new User
        {
            Name = model.Name,
            Role = model.Role ?? "user",
        };
        _userContext.Users.Add(user);
        
        UserCredentials userCreds = new UserCredentials
        {
            UserId = user.Id,
            PasswordHash = PasswordHelper.HashPassword(model.Password, _configuration["JWT:Salt"]),
            RefreshToken = _tokenService.CreateRefreshToken()
        };
        _userCredentialsContext.UserCredentials.Add(userCreds);
        await _userContext.SaveChangesAsync();
        await _userCredentialsContext.SaveChangesAsync();
        
        var accessToken = _tokenService.GenerateToken(user, out DateTime expires);

        return new
        {
            token = accessToken, refreshToken = userCreds.RefreshToken, tokenExpires = expires, userId = user.Id
        };
    }
    
    // Get all Users.
    public async Task<List<User>> GetUsers()
    {
        return await _userContext.Users.ToListAsync();
    }
    
    // Get User with certain id.
    public async Task<User> GetUser(long id)
    {
        return await _userContext.Users.FindAsync(id);
    }
    
    public async Task<User> GetUser(string name)
    {
        return await _userContext.Users.FirstOrDefaultAsync(u => (u.Name == name));
    }
    
    // Update User with certain id.
    public async Task<User?> UpdateUser(long id, User userData)
    {
    
        var existingUser = await _userContext.Users.FindAsync(id);
        if (existingUser == null)
        {
            return null;
        }
    
        existingUser.Name = userData.Name;
        await _userContext.SaveChangesAsync();
        
        return existingUser;
    }
    
    public async Task<string> DeleteUser(long id)
    {
        var user = await _userContext.Users.FindAsync(id);
        if (user == null)
        {
            return "User does not exist";
        }
    
        _userContext.Users.Remove(user);
        await _userContext.SaveChangesAsync();
    
        return "User deleted";
    }
    
}