using Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ProductsService: IProductsService
    {
        IProductsRepository _iproductRepository;
        public ProductsService(IProductsRepository i)
        {
            this._iproductRepository = i;
        }
        public async Task<IEnumerable<Product>> GetAll()
        {
            return await this._iproductRepository.GetAll();

        }
        public async Task<Product> Get(int id)
        {
            return await this._iproductRepository.Get(id);
        }
        public async Task<IEnumerable<Product>> getProducts(int position, int skip, string? desc, int? maxPrice, int? minPrice, int?[] categoryIds)
        {
            return await this._iproductRepository.getProducts(position, skip, desc, maxPrice, minPrice, categoryIds);
        }
    }
}
