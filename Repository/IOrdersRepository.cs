using Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
namespace Repository
{
    public interface IOrdersRepository
    {
        public  Task<Order> GetOrder(int id);
        public Task<Order> Post(Order order);
    }
}
