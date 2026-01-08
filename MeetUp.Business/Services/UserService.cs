using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using MeetUp.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Business.Services;

public class UserService :  IUserService
{
    
    private readonly UserContext _context;

    public UserService(UserContext context)
    {
        _context = context;
    }
    
    // Create new User.
    public async Task<User> CreateUser(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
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