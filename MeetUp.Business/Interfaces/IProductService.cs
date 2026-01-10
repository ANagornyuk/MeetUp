using MeetUp.Core.Entities;

namespace MeetUp.Business.Interfaces;

public interface IProductService
{
    public Task<Product> CreateProduct(Product user);
    
    public Task<Product?> GetProduct(long id);

    public Task<List<Product>> GetProducts();

    public Task<Product?> UpdateProduct(long id, Product userData);
    
    public Task<string> DeleteProduct(long id);

}