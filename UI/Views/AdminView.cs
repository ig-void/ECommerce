using Buisness.Interfaces;
using Buisness.Services;
using ConsoleTables;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using Utilities.HelperFunctions;

namespace UI.Views
{
    public class AdminView
    {
        IProductService _prodService;
        IOrderService _orderService;
        public AdminView()
        {
            _orderService = new OrderService();
            _prodService = new ProductService();
        }
        public async Task AddProductAsync()
        {
            Console.WriteLine("Enter detials to add prduct: ");
            Console.Write("Enter product name: ");
            string name = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name can not be empty!");
                Console.Write("Enter product name: ");
                name = Console.ReadLine();
            }
            Console.Write("Enter product price");
            decimal price = InputHelper.GetDecimal();
            Console.Write("Enter available stocks: ");
            int stocks = InputHelper.GetInt();
            var result = await _prodService.AddProductAsync(name ,price , stocks);
            Console.WriteLine(result);
        }
        public async Task UpdateStocksAsync()
        {
            var products = await _prodService.GetAllProductAsync();
            var table = new ConsoleTable("ProductId", "Product name", "Product Price", "Stock","Active/Inactive");
            foreach (var p in products)
            {
                string activity = p.IsActive ? "Active" : "Inactive";
                table.AddRow(p.Id, p.Name, p.Price, p.Stock,activity);
            }
            Console.WriteLine("All Products: ");
            table.Write();
            Console.Write("Enter Id of the product to update its stock: ");
            int prodId = InputHelper.GetInt();
            Console.Write("Enter the updated stocks for this products");
            int quant = InputHelper.GetInt();
            var result = await _prodService.UpdateStocksAsync(prodId, quant);
            Console.WriteLine(result);
        }
        public async Task ShowAllOrdersAsync()
        {
            Console.WriteLine("All Orders: ");
            var orders = await _orderService.GetAllOrdersAsync();
            var table = new ConsoleTable("Order Id","Buyer's mail", "Product Name", "Quantity", "Total Price", "Order Date","Order status");
            foreach (var o in orders)
            {
                table.AddRow(o.OrderId,o.Email, o.ProductName, o.Qty, o.TotalPrice, o.OrderDate,o.Status);
            }
            table.Write();
        }
    }
}
