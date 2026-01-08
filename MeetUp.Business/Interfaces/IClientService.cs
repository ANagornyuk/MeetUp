using MeetUp.Core.Entities;

namespace MeetUp.Business.Interfaces;

public interface IClientService
{
    public Task<Client> CreateClient(Client user);
    
    public Task<Client> GetClient(long id);

    public Task<List<Client>> GetClients();

    public Task<Client?> UpdateClient(long id, Client userData);
    
    public Task<string> DeleteClient(long id);

}