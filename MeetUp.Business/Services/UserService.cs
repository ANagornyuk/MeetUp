using Meetup.Business;
using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using MeetUp.Core.Models;
using MeetUp.Infrastructure;
using MeetUp.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Business.Services;

public class UserService :  IUserService
{
    
    private readonly IConfiguration _configuration;
    private readonly TokenService _tokenService;
    private readonly MeetUpDbContext _context;

    public UserService(
        IConfiguration configuration,
        TokenService tokenService,
        MeetUpDbContext context
        )
    {
        _configuration = configuration;
        _tokenService = tokenService;
        _context = context;
    }
    
    // Create new User.
    public async Task<object> CreateUser(LoginModel model)
    {
        User user = new User
        {
            Name = model.Name,
            Role = model.Role ?? "user",
        };
        _context.Users.Add(user);
        
        UserCredentials userCreds = new UserCredentials
        {
            UserId = user.Id,
            PasswordHash = PasswordHelper.HashPassword(model.Password, _configuration["JWT:Salt"]),
            RefreshToken = _tokenService.CreateRefreshToken()
        };
        _context.UserCredentials.Add(userCreds);
        await _context.SaveChangesAsync();
        
        var accessToken = _tokenService.GenerateToken(user, out DateTime expires);

        return new
        {
            token = accessToken, refreshToken = userCreds.RefreshToken, tokenExpires = expires, userId = user.Id
        };
    }
    
    // Get all Users.
    public async Task<List<User>> GetUsers()
    {
        return await _context.Users.ToListAsync();
    }
    
    // Get User with certain id.
    public async Task<User> GetUser(long id)
    {
        return await _context.Users.FindAsync(id);
    }
    
    public async Task<User> GetUser(string name)
    {
        return await _context.Users.FirstOrDefaultAsync(u => (u.Name == name));
    }
    
    // Update User with certain id.
    public async Task<User?> UpdateUser(long id, User userData)
    {
    
        var existingUser = await _context.Users.FindAsync(id);
        if (existingUser == null)
        {
            return null;
        }
    
        existingUser.Name = userData.Name;
        await _context.SaveChangesAsync();
        
        return existingUser;
    }
    
    public async Task<string> DeleteUser(long id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return "User does not exist";
        }
    
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    
        return "User deleted";
    }
    
}