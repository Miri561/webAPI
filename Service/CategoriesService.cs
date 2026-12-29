using Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class CategoriesService:ICategoriesService
    {
        ICategoriesRepository _icategoriesRepository;
        public CategoriesService(ICategoriesRepository i)
        {
            this._icategoriesRepository = i;
        }
        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await this._icategoriesRepository.GetCategories();
        }
    }
}
