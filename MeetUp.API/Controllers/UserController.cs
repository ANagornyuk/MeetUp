using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeetUp.Models;
using Newtonsoft.Json;

namespace MeetUp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly UserContext _context;

    public UserController(UserContext context)
    {
        _context = context;
    }
    
    [HttpPost]
    // Create new User.
    public async Task<ActionResult<User>> PostUser(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok();
    }
    
    // Get all Users.
    [HttpGet]
    public async Task<ActionResult<string>> GetUsers()
    {
        List<User> users = await _context.Users.ToListAsync();
        string json = JsonConvert.SerializeObject(users);
        return json;
    }
    
    // Get User with certain id.
    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(long id)
    {
        var user = await _context.Users.FindAsync(id);
    
        if (user == null)
        {
            return NotFound();
        }
    
        return user;
    }
    
    // Update User with certain id.
    [HttpPut("{id}")]
    public async Task<ActionResult<User>> UpdateUser(long id, User userData)
    {
    
        var existing_user = await _context.Users.FindAsync(id);
        if (existing_user == null)
        {
            return NotFound();
        }
    
        existing_user.Name = userData.Name;
        await _context.SaveChangesAsync();
        
        return Ok();
    }
    
    // Remove User with certain id.
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(long id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }
    
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    
        return NoContent();
    }
}