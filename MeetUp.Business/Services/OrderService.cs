using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using MeetUp.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Business.Services;

public class OrderService :  IOrderService
{
    
    private readonly OrderContext _context;

    public OrderService(OrderContext context)
    {
        _context = context;
    }
    
    // Create new Order.
    public async Task<Order> CreateOrder(Order user)
    {
        _context.Orders.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }
    
    // Get all Orders.
    public async Task<List<Order>> GetOrders()
    {
        return await _context.Orders.ToListAsync();
    }
    
    // Get Order with certain id.
    public async Task<Order> GetOrder(long id)
    {
        return await _context.Orders.FindAsync(id);
    }
    
    // Update Order with certain id.
    public async Task<Order?> UpdateOrder(long id, Order userData)
    {
    
        var existingOrder = await _context.Orders.FindAsync(id);
        if (existingOrder == null)
        {
            return null;
        }
    
        // existingOrder.Name = userData.Name;
        await _context.SaveChangesAsync();
        
        return existingOrder;
    }
    
    public async Task<string> DeleteOrder(long id)
    {
        var user = await _context.Orders.FindAsync(id);
        if (user == null)
        {
            return "Order does not exist";
        }
    
        _context.Orders.Remove(user);
        await _context.SaveChangesAsync();
    
        return "Order deleted";
    }
}