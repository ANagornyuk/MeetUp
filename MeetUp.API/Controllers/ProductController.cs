using MeetUp.API;
using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace MeetUp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService service)
    {
        _productService = service;
    }
    
    [HttpPost]
    // Create new Product.
    public async Task<ActionResult<Product>> PostProduct(Product product)
    {
        await _productService.CreateProduct(product);
        
        return Ok(ApiResponse<Product>.Ok(product, "Product created successfully"));

    }
    
    // Get all Products.
    [HttpGet]
    public async Task<ActionResult<string>> GetProducts()
    {
        var products = await _productService.GetProducts();
        string json = JsonConvert.SerializeObject(products);
        return json;
    }
    
    // Get Product with certain id.
    [HttpGet("{id}")]
    public async Task<ApiResponse<Product>> GetProduct(long id)
    {
        var product = await _productService.GetProduct(id);
    
        return (product == null) ?
        ApiResponse<Product>.Fail($"Product with id:{ id } is not found.", 404)
        :
        ApiResponse<Product>.Ok(product,$"Product retreated.");
    }
    
    // Update Product with certain id.
    [HttpPut("{id}")]
    public async Task<ActionResult<Product>> UpdateProduct(long id, Product productData)
    {
    
        var existingProduct = await _productService.UpdateProduct(id, productData);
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
        var deleteProduct = await _productService.DeleteProduct(id);
        if (deleteProduct == "Product does not exist")
        {
            return NotFound();
        }
        
        return NoContent();
    }
    
    
}