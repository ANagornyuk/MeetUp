using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace MeetUp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly IOrderService _userService;

    public OrderController(IOrderService service)
    {
        _userService = service;
    }
    
    [HttpPost]
    // Create new Order.
    public async Task<ActionResult<Order>> PostOrder(Order user)
    {
        await _userService.CreateOrder(user);
        
        // error handle here.

        return Ok();
    }
    
    // Get all Orders.
    [HttpGet]
    public async Task<ActionResult<string>> GetOrders()
    {
        var users = await _userService.GetOrders();
        string json = JsonConvert.SerializeObject(users);
        return json;
    }
    
    // Get Order with certain id.
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(long id)
    {
        var user = await _userService.GetOrder(id);
    
        if (user == null)
        {
            return NotFound();
        }
    
        return user;
    }
    
    // Update Order with certain id.
    [HttpPut("{id}")]
    public async Task<ActionResult<Order>> UpdateOrder(long id, Order userData)
    {
    
        var existingOrder = await _userService.UpdateOrder(id, userData);
        if (existingOrder == null)
        {
            return NotFound();
        }
        
        return Ok();
    }
    
    // Remove Order with certain id.
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteOrder(long id)
    {
        var delete_user = await _userService.DeleteOrder(id);
        if (delete_user == "Order does not exist")
        {
            return NotFound();
        }
        
        return NoContent();
    }
}