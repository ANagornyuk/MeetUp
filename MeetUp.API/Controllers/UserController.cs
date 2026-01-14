using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using MeetUp.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace MeetUp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService service)
    {
        _userService = service;
    }
    
    [HttpPost]
    // Create new User.
    public async Task<ActionResult<User>> PostUser(LoginModel user)
    {
        
        // error handle here.

        return Ok(await _userService.CreateUser(user));
    }
    
    // Get all Users.
    [HttpGet]
    public async Task<ActionResult<string>> GetUsers()
    {
        var users = await _userService.GetUsers();
        string json = JsonConvert.SerializeObject(users);
        return json;
    }
    
    // Get User with certain id.
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<User>> GetUser(long id)
    {
        var user = await _userService.GetUser(id);
    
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
    
        var existingUser = await _userService.UpdateUser(id, userData);
        if (existingUser == null)
        {
            return NotFound();
        }
        
        return Ok();
    }
    
    // Remove User with certain id.
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(long id)
    {
        var delete_user = await _userService.DeleteUser(id);
        if (delete_user == "User does not exist")
        {
            return NotFound();
        }
        
        return NoContent();
    }
}