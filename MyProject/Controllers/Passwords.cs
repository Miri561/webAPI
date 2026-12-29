using Microsoft.AspNetCore.Mvc;
using Service;
//using Zxcvbn;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Passwords : ControllerBase
    {
        IPasswordsService _iservice2;
        public Passwords(IPasswordsService iservice2)
        {
            _iservice2 = iservice2;
        }
        // GET: api/<Passwords>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<Passwords>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<Passwords>
        [HttpPost]
        public IActionResult Post([FromBody] string pass)
        {
            var res = _iservice2.Post(pass);
            return Ok(res);
        }

        // PUT api/<Passwords>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<Passwords>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
