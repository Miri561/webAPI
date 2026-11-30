using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public interface IOrdersService
    {
        public Task<Order> GetOrder(int id);
        public Task<Order> Post(Order order);
    }
}
