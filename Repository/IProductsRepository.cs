using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public interface IProductsRepository
    {
        public Task<IEnumerable<Product>> GetAll();
        public Task<Product> Get(int id);
        public  Task<IEnumerable<Product>> getProducts(int position, int skip, string? desc, int? maxPrice, int? minPrice, int?[] categoryIds);
    }
}
