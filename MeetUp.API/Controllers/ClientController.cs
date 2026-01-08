using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace MeetUp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientController : ControllerBase
{
    private readonly IClientService _userService;

    public ClientController(IClientService service)
    {
        _userService = service;
    }
    
    [HttpPost]
    // Create new Client.
    public async Task<ActionResult<Client>> PostClient(Client user)
    {
        await _userService.CreateClient(user);
        
        // error handle here.

        return Ok();
    }
    
    // Get all Clients.
    [HttpGet]
    public async Task<ActionResult<string>> GetClients()
    {
        var users = await _userService.GetClients();
        string json = JsonConvert.SerializeObject(users);
        return json;
    }
    
    // Get Client with certain id.
    [HttpGet("{id}")]
    public async Task<ActionResult<Client>> GetClient(long id)
    {
        var user = await _userService.GetClient(id);
    
        if (user == null)
        {
            return NotFound();
        }
    
        return user;
    }
    
    // Update Client with certain id.
    [HttpPut("{id}")]
    public async Task<ActionResult<Client>> UpdateClient(long id, Client userData)
    {
    
        var existingClient = await _userService.UpdateClient(id, userData);
        if (existingClient == null)
        {
            return NotFound();
        }
        
        return Ok();
    }
    
    // Remove Client with certain id.
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteClient(long id)
    {
        var delete_user = await _userService.DeleteClient(id);
        if (delete_user == "Client does not exist")
        {
            return NotFound();
        }
        
        return NoContent();
    }
}