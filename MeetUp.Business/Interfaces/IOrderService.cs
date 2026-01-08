using MeetUp.Core.Entities;

namespace MeetUp.Business.Interfaces;

public interface IOrderService
{
    public Task<Order> CreateOrder(Order user);
    
    public Task<Order> GetOrder(long id);

    public Task<List<Order>> GetOrders();

    public Task<Order?> UpdateOrder(long id, Order userData);
    
    public Task<string> DeleteOrder(long id);

}