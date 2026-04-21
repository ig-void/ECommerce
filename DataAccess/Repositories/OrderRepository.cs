using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository()
        {
            _context = new AppDbContext();
        }

        public async Task AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await SaveAsync();
        }

        public async Task<List<Order>> GetAllAsync()
        {
           return await _context.Orders
                .Include(o => o.Product)
                .Include(o=> o.User)
                .ToListAsync();
        }

        public async Task<Order> GetByProAndUserIdAsync(int userId, int prodId)
        {
            return await _context.Orders
                 .Include(o => o.Product)
                 .Include(o => o.User)
                 .FirstOrDefaultAsync(o => o.ProductId == prodId && o.UserId == userId && o.Status == Shared.Enums.OrderStatus.Placed);
        }

        public async Task<List<Order>> GetMyOrderAsync(int userId)
        {
            return await _context.Orders
                .Include(o => o.Product)
                .Include (o => o.User)
                .Where(o => o.UserId == userId && o.Status == Shared.Enums.OrderStatus.Placed)
                .ToListAsync();
        }

        public async Task<Order> GetOrderById(int orderId)
        {
            return await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.Status == Shared.Enums.OrderStatus.Placed);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
