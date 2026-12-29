using Entities;

namespace Repository
{
    public interface IUsersRepository
    {
     
        Task<IEnumerable<User>> Get();
        Task<User> Get(int id);
       // Users Login(Users u);
        Task<User> Post(User u);
        Task<User> PostLogIn(User user2);
        Task Put(int id, User putuser);
        Task Delete(int id);

    }
}

/*public interface IUserRepository
{
    Task<IEnumerable<User>> Get();
    Task<User> GetById(int id);
    User Login(LoginUser loginUser);
    Task<User> Post(User user);
    void Put(int id, User userToUpdate);
}*/