using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace MeetUp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _userService;

    public ProductController(IProductService service)
    {
        _userService = service;
    }
    
    [HttpPost]
    // Create new Product.
    public async Task<ActionResult<Product>> PostProduct(Product user)
    {
        await _userService.CreateProduct(user);
        
        // error handle here.

        return Ok();
    }
    
    // Get all Products.
    [HttpGet]
    public async Task<ActionResult<string>> GetProducts()
    {
        var users = await _userService.GetProducts();
        string json = JsonConvert.SerializeObject(users);
        return json;
    }
    
    // Get Product with certain id.
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(long id)
    {
        var user = await _userService.GetProduct(id);
    
        if (user == null)
        {
            return NotFound();
        }
    
        return user;
    }
    
    // Update Product with certain id.
    [HttpPut("{id}")]
    public async Task<ActionResult<Product>> UpdateProduct(long id, Product userData)
    {
    
        var existingProduct = await _userService.UpdateProduct(id, userData);
        if (existingProduct == null)
        {
            return NotFound();
        }
        
        return Ok();
    }
    
    // Remove Product with certain id.
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProduct(long id)
    {
        var deleteProduct = await _userService.DeleteProduct(id);
        if (deleteProduct == "Product does not exist")
        {
            return NotFound();
        }
        
        return NoContent();
    }
}