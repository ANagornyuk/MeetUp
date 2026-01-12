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

    public UserService(UserContext userContext,  UserCredentialsContext userCredentialsContext)
    {
        _userContext = userContext;
        _userCredentialsContext = userCredentialsContext;
    }
    
    // Create new User.
    public async Task<User> CreateUser(LoginModel model)
    {
        User user = new User { Name = model.Name };
        _userContext.Users.Add(user);

        var salt = PasswordHelper.CreateSalt();

        UserCredentials userCreds = new UserCredentials
        {
            UserId = user.Id,
            PasswordHash = PasswordHelper.HashPassword(model.Password, salt),
        };
        _userCredentialsContext.UserCredentials.Add(userCreds);
        await _userContext.SaveChangesAsync();
        await _userCredentialsContext.SaveChangesAsync();

        return user;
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