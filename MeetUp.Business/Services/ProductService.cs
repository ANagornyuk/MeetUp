using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using MeetUp.Infrastructure;
using MeetUp.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Business.Services;

public class ProductService :  IProductService
{
    
    private readonly MeetUpDbContext _context;

    public ProductService(MeetUpDbContext context)
    {
        _context = context;
    }
    
    // Create new Product.
    public async Task<Product> CreateProduct(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }
    
    // Get all Products.
    public async Task<List<Product>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }
    
    // Get Product with certain id.
    public async Task<Product?> GetProduct(long id)
    {
        return await _context.Products.FindAsync(id);
    }
    
    // Update Product with certain id.
    public async Task<Product?> UpdateProduct(long id, Product productData)
    {
    
        var existingProduct = await _context.Products.FindAsync(id);
        if (existingProduct == null)
        {
            return null;
        }
    
        existingProduct.Name = productData.Name;
        await _context.SaveChangesAsync();
        
        return existingProduct;
    }
    
    public async Task<string> DeleteProduct(long id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return "Product does not exist";
        }
    
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    
        return "Product deleted";
    }
    
}