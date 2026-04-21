using Buisness.Interfaces;
using DataAccess.Entities;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using Shared.Constants;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Buisness.Services
{
    public class ProductService : IProductService
    {
        IProductRepository _prodRepo;
        public ProductService() 
        {
            _prodRepo = new ProductRepository();
        }

        public async Task<string>  AddProductAsync(string name, decimal price, int stocks)
        {
            if (stocks <= 0) return Messages.EmptyStocks;
            if (price <= 0) return Messages.InvalidPrice;
            Product prod = new Product
            {
                Name = name,
                Price = price,
                Stock = stocks,
                IsActive = true

            };
            await _prodRepo.AddAsync(prod);
            return Messages.ProductAdded;
        }

        public async Task<List<Product>> GetActiveProductAsync()
        {
          return await _prodRepo.GetAllActiveAsync();
        }

        public async Task<List<Product>> GetAllProductAsync()
        {
            return await _prodRepo.GetAllAsync();
        }

        public async Task<string> UpdateStocksAsync(int prodId, int updatedStocks)
        {
           var product = await _prodRepo.GetProductByProdIdAsync(prodId);
            if(product == null) return Messages.ProdInExist;
            if (updatedStocks <= 0) return Messages.InvalidQuant;
            product.Stock = updatedStocks;
            await _prodRepo.SaveAsync();
            return Messages.StockUpdated;
        }
    }
}
