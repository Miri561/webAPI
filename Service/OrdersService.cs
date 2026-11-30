using Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class OrdersService: IOrdersService
    {
        IOrdersRepository _iordersRepository;
        public OrdersService(IOrdersRepository i)
        {
            this._iordersRepository = i;
        }
        public async Task<Order> GetOrder(int id)
        {
            return await this._iordersRepository.GetOrder(id);

        }
        public async Task<Order> Post(Order order)
        {
            return await _iordersRepository.Post(order);
        }
    }
}
