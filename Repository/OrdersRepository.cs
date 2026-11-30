using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace Repository
{
    public class OrdersRepository: IOrdersRepository
    {
        AdoHomeworkContext dbc;
        public OrdersRepository(AdoHomeworkContext a)
        {
            this.dbc = a;
        }
        public async Task<Order> GetOrder(int id)
        {
            return await this.dbc.Orders.FindAsync(id);
        }

        public async Task<Order> Post(Order order)
        {
             dbc.Orders.Add(order);
            await this.dbc.SaveChangesAsync();
            return order;
        }
    }
}
