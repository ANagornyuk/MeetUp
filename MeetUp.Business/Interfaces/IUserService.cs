using MeetUp.Core.Entities;
using MeetUp.Core.Models;

namespace MeetUp.Business.Interfaces;

public interface IUserService
{
    public Task<object> CreateUser(LoginModel model);
    
    public Task<User> GetUser(long id);
    
    public Task<User> GetUser(string id);

    public Task<List<User>> GetUsers();

    public Task<User?> UpdateUser(long id, User userData);
    
    public Task<string> DeleteUser(long id);


}