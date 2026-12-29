using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public interface ICategoriesService
    {
        public  Task<IEnumerable<Category>> GetCategories();
    }
}
