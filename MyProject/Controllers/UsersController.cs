
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Entities;
using Service;
using DTOs;
using AutoMapper;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        IConfiguration configuration;
        ILogger<UsersController> logger;
        static IPasswordsService passwords;
        private IUsersService _iservice;
        IMapper mapper;
        public UsersController(IUsersService iservice, IConfiguration ic, ILogger<UsersController> l, IMapper im)
        {
           _iservice= iservice;
            configuration = ic;
            logger = l;
            mapper = im;
            passwords = new PasswordsService();
        }
        // GET: api/<UsersController>
      //  [HttpGet]
       /* public IEnumerable<string> Get()
        {
            return new string[] { "China", "Japan", "Israel" };
        }
*/
        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTOs>> Get(int id)
        {
            /* try {
                 Users r = _iservice.Get(id);
                 if(r == null)
                 {
                     return NotFound();
                 }
                 return Ok(r);
             }


             catch (Exception e) {
                 return NotFound();
             }*/
            User u = await this._iservice.Get(id);
            UserDTOs ud= this.mapper.Map<User, UserDTOs>(u);
            return Ok(ud);
        }

        // POST api/<UsersController>
      //  static string FilePath = "User.txt";
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] User user)
        {
            int passwordStrength = passwords.Post(user.Password);

            if (passwordStrength < int.Parse(configuration["passwordStrength"]))
            {
                return BadRequest("not a strong password");
            }
            await _iservice.Post(user); 
            return CreatedAtAction(nameof(Get),new { id = user.Id },user);

        }

       [HttpPost("Login")]
        public async Task<ActionResult<User>> PostLogIn([FromBody] User user2)
        {
            var user = await  _iservice.PostLogIn(user2);
           
           if (user == null)
            {
                return NotFound();
            }
            logger.LogInformation("user sucssesfuly log in");
            return Ok(user);
        }


        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] User putuser)
        {
            logger.LogInformation("user sucssesfuly updated sucssesfuly");
            int paswordsStrength = passwords.Post(putuser.Password);
            if (paswordsStrength< int.Parse(configuration["passwordStrength"]))
            {
                return BadRequest("not a strong password");
            }

           await _iservice.Put(id,putuser);
            return Ok();
        }
        // DELETE api/<UsersController>/5
     /*   [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
           await _iservice.Delete(id);
        }*/
    }
}
