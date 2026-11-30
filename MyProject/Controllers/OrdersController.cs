using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        // GET: api/<OrdersController>
        private IOrdersService _iordersService;
        IMapper mapper;
        public OrdersController(IOrdersService i, IMapper imapper)
        {
            this._iordersService = i;
            this.mapper = imapper;
        }
        [HttpGet]
        /*public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }*/

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<OrderDTOs> GetOrder(int id)
        {
            Order o= await this._iordersService.GetOrder(id);
            OrderDTOs od = this.mapper.Map<Order, OrderDTOs>(o);
            return od;
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<OrderDTOs> Post([FromBody] OrderDTOs order)
        {
            Order odt = this.mapper.Map<OrderDTOs, Order>(order);
            //Order od = this.mapper.Map<OrderDTOs, Order>(order);
            Order o = await this._iordersService.Post(odt);
            OrderDTOs odd = this.mapper.Map<Order, OrderDTOs>(o);
            return odd;
        }
        
 

        /*public async Task<OrderDTOs> Post([FromBody] OrderDTOs order)
        {
           
            Order od = this.mapper.Map<OrderDTOs, Order>(order);
            Order o = await this._iordersService.Post(od);

            return o;
        }
*/
        // PUT api/<OrdersController>/5
        /*[HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }*/

        // DELETE api/<OrdersController>/5
        /* [HttpDelete("{id}")]
         public void Delete(int id)
         {
         }*/
    }
}
