using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository()
        {
            _context = new AppDbContext();
        }

        public async Task AddAsync(Product p)
        {
            await _context.Products.AddAsync(p);
            await SaveAsync();
        }

        public async Task<List<Product>> GetAllActiveAsync()
        {
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .ToListAsync();
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Product> GetProductByProdIdAsync(int prodId)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == prodId && p.IsActive);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
