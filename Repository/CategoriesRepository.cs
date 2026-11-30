using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class CategoriesRepository: ICategoriesRepository
    {
        AdoHomeworkContext dbc;
        public CategoriesRepository(AdoHomeworkContext a)
        {
            this.dbc = a;
        }

        public async Task<IEnumerable<Category>> GetCategories()
        {

            return await  this.dbc.Categories.ToListAsync();
        }
    }
}
