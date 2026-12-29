using Entities;
using Repository;
using System.Text.Json;
//using Zxcvbn;

namespace Service
{
    public class UsersService : IUsersService
    {
        // GET: api/<UsersController>
        private IUsersRepository _irepository;
        public UsersService(IUsersRepository irepository)
        {
            _irepository= irepository;
        }
        public IEnumerable<string> Get()
        {
            return new string[] { "China", "Japan", "Israel" };
        }

        // GET api/<UsersController>/5

        public async Task<User> Get(int id)
        {

            return await _irepository.Get(id);
        }

        // POST api/<UsersController>
        static string FilePath = "User.txt";

        public async Task<User> Post(User user)
        {

            return await _irepository.Post(user);

        }


        public async Task<User> PostLogIn(User user2)
        {

            return await _irepository.PostLogIn(user2);

        }

        // PUT api/<UsersController>/5

        public async Task Put(int id, User putuser)
        {
            await _irepository.Put(id, putuser);

        }
        // DELETE api/<UsersController>/5

        public async Task Delete(int id)
        {
            await _irepository.Delete(id);
        }
    }


    public class PasswordsService : IPasswordsService
    {
        // GET: api/<Passwords>

       /* public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }*/

        // GET api/<Passwords>/5

       /* public string Get(int id)
        {
            return "value";
        }*/

        // POST api/<Passwords>

        public int Post(string pass)
        {
            var re = Zxcvbn.Core.EvaluatePassword(pass);
            return re.Score;
           // return 4;
        }

        // PUT api/<Passwords>/5

        /*public async Task Put(int id, string value)
        {
        }

        // DELETE api/<Passwords>/5

        public async Task Delete(int id)
        {
        }*/
    }
}

