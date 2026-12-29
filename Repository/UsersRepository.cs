using System.Text.Json;
using Entities;
using Microsoft.EntityFrameworkCore;
namespace Repository
{

    
    /*Task<Users> GetById(int id);
    Users Login(Users u);
    
    Users PostLogIn(Users user2);*/
    
    public class UsersRepository : IUsersRepository
    {
        AdoHomeworkContext dbc;
        public UsersRepository(AdoHomeworkContext d)
        {
            this.dbc= d;
            
        }
        public  async Task<IEnumerable<User>> Get()
        {
            return await dbc.Users.ToListAsync();
        }
        public async Task<User> Get(int id)
        {
            
            return await dbc.Users.FindAsync(id);
        }

        // GET api/<UsersController>/5

      

        // POST api/<UsersController>

        public async Task<User> Post(User u)
        {

           dbc.Users.AddAsync(u);
          await dbc.SaveChangesAsync();




            return u;
        }
        
        public async Task<User> GetById(int id)
        {
            return await dbc.Users.FirstOrDefaultAsync(u => u.Id == id);
        }
        public async Task<User> PostLogIn(User user2)
        {
            return await (dbc.Users.Where(u => u.Useremail == user2.Useremail && u.Password == user2.Password)).FirstOrDefaultAsync();
        }
        //

        // PUT api/<UsersController>/5

        public async Task Put(int id, User putuser)
        {
            putuser.Id = id;

            dbc.Users.Update(putuser);
            await dbc.SaveChangesAsync();
           
        }
        public async Task Delete(int id)
        {
        }

    }
}
