using MeetUp.Business.Interfaces;
using MeetUp.Core.Entities;
using MeetUp.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Business.Services;

public class ClientService :  IClientService
{
    
    private readonly ClientContext _context;

    public ClientService(ClientContext context)
    {
        _context = context;
    }
    
    // Create new Client.
    public async Task<Client> CreateClient(Client user)
    {
        _context.Clients.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }
    
    // Get all Clients.
    public async Task<List<Client>> GetClients()
    {
        return await _context.Clients.ToListAsync();
    }
    
    // Get Client with certain id.
    public async Task<Client> GetClient(long id)
    {
        return await _context.Clients.FindAsync(id);
    }
    
    // Update Client with certain id.
    public async Task<Client?> UpdateClient(long id, Client userData)
    {
    
        var existingClient = await _context.Clients.FindAsync(id);
        if (existingClient == null)
        {
            return null;
        }
    
        // existingClient.Name = userData.Name;
        await _context.SaveChangesAsync();
        
        return existingClient;
    }
    
    public async Task<string> DeleteClient(long id)
    {
        var user = await _context.Clients.FindAsync(id);
        if (user == null)
        {
            return "Client does not exist";
        }
    
        _context.Clients.Remove(user);
        await _context.SaveChangesAsync();
    
        return "Client deleted";
    }
}