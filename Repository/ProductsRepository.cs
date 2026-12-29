using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class ProductsRepository : IProductsRepository
    {
        AdoHomeworkContext dbc;
        public ProductsRepository(AdoHomeworkContext a)
        {
            this.dbc = a;
        }
        public async Task<IEnumerable<Product>> GetAll()
        {
            return await dbc.Products.ToListAsync();

        }
        public async Task<Product> Get(int id)
        {
            return await dbc.Products.FindAsync(id);

        }
        public async Task<IEnumerable<Product>> getProducts(int position, int skip, string? desc, int? maxPrice, int? minPrice, int?[] categoryIds) {

            var query = dbc.Products.Include(product => product.Category).Where(product =>
        (desc == null ? (true) : (product.Descraption.Contains(desc)))
        && ((minPrice == null) ? (true) : (product.Price >= minPrice))
        && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
        && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId))))
        .OrderBy(product => product.Price);

            //  Console.WriteLine(query.ToQueryString());
            /*   IEnumerable<Product> products = await query.Skip((position - 1) * skip)
               .Take(skip).Include(product => product.Category).ToListAsync();*/
            //var total = await query.CountAsync();
            IEnumerable<Product> o= await query.ToListAsync();
            return o;
    }
    }
}
