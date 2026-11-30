using Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public interface ICategoriesRepository
    {
        public Task<IEnumerable<Category>> GetCategories();
    }
}
