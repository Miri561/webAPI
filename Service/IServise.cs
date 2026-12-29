using Entities;

namespace Service
{
    public interface IUsersService
    {
        Task Delete(int id);
        IEnumerable<string> Get();
        Task<User>  Get(int id);
        Task<User> Post(User user);
        Task<User> PostLogIn(User user2);
        Task Put(int id, User putuser);
    }
}