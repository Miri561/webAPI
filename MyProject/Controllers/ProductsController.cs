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
    public class ProductsController : ControllerBase
    {
        // GET: api/<ProductsController>
        private IProductsService _iproductsService;
        IMapper _mapper;
        public ProductsController(IProductsService iproductsService, IMapper mapper)
        {
            this._iproductsService= iproductsService;
            this._mapper= mapper;
        }
        /* public OrderitemsController(IOrdersService i)
         {
             this._iordersService = i;
         }*/
        //[HttpGet]
     /*   public async Task<IEnumerable<ProductDTOs>> Get()
        {
            IEnumerable<Product> p=await this._iproductsService.GetAll();
            IEnumerable<ProductDTOs> pdtos= this._mapper.Map < IEnumerable<Product>,IEnumerable<ProductDTOs>>(p);
            return pdtos;

        }*/

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ProductDTOs> Get(int id)
        {
            Product p= await this._iproductsService.Get(id);
            ProductDTOs pd = _mapper.Map<Product, ProductDTOs>(p);
            return pd;
        }

        // POST api/<ProductsController>
        //[HttpPost]
       /* public void Post([FromBody] string value)
        {
        }*/

        // PUT api/<ProductsController>/5
    /*    [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }*/

        // DELETE api/<ProductsController>/5
       /* [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }*/
        [HttpGet]
        public async Task<IEnumerable<ProductDTOs>> getProducts(int position, int skip, string? desc, int? maxPrice, int? minPrice, int?[] categoryIds)
        {
            IEnumerable<Product> p = await  this._iproductsService.getProducts(position, skip, desc, maxPrice, minPrice, categoryIds);
        
        IEnumerable<ProductDTOs> pdtos = this._mapper.Map<IEnumerable<Product>, IEnumerable<ProductDTOs>>(p);
            return pdtos;
           // return this._iproductsService.getProducts(position,  skip, desc,  maxPrice, minPrice,  categoryIds);
        }
    }
}
