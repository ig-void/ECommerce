using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllActiveAsync();
        Task<List<Product>> GetAllAsync();
        Task<Product> GetProductByProdIdAsync(int prodId);
        Task AddAsync(Product p);
        Task SaveAsync();
    }
}
