using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Interfaces
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task SaveAsync();
        Task<Order> GetByProAndUserIdAsync(int userId , int prodId);
        Task<List<Order>> GetMyOrderAsync(int userId);
        Task<Order> GetOrderById(int orderId);
        Task<List<Order>> GetAllAsync();
    }
}
