using DataAccess.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Buisness.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetActiveProductAsync();
        Task<List<Product>> GetAllProductAsync();
        Task<string> UpdateStocksAsync(int prodId, int updatedStocks);
        Task<string> AddProductAsync(string name ,decimal price ,int stocks);
    }
}
