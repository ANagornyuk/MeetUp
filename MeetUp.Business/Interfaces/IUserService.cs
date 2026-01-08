using MeetUp.Core.Entities;

namespace MeetUp.Business.Interfaces;

public interface IUserService
{
    public Task<User> CreateUser(User user);
    
    public Task<User> GetUser(long id);

    public Task<List<User>> GetUsers();

    public Task<User?> UpdateUser(long id, User userData);
    
    public Task<string> DeleteUser(long id);


}