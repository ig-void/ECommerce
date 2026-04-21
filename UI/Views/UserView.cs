using Buisness.Interfaces;
using Buisness.Services;
using ConsoleTables;
using System;
using System.Collections.Generic;
using System.Text;
using Utilities.HelperFunctions;

namespace UI.Views
{
    public class UserView
    {
        IProductService _prodService;
        IOrderService _orderService;
        public UserView()
        {
            _prodService = new ProductService();
            _orderService = new OrderService();
        }
        public async Task ShowProducts ()
        {
            var products =await _prodService.GetActiveProductAsync();
            var table =new  ConsoleTable("ProductId","Product name" ,"Product Price", "Stock");
            foreach(var p in products)
            {
                table.AddRow(p.Id,p.Name , p.Price , p.Stock);
            }
            table.Write();
        }
        public async Task PlaceOrder()
        {
            await ShowProducts();
            Console.Write("Enter the product Id you with to buy!");
            int id = InputHelper.GetInt();
            Console.Write("Enter the Quantity of the product");
            int quant = InputHelper.GetInt();
            var result = await _orderService.PlaceOrderAsync(id , quant);
            Console.WriteLine(result);
        }
        public async Task ViewMyOrdersAsync()
        {
            Console.WriteLine("Your orders");
            var orders =await _orderService.GetMyOrders();
            var table = new ConsoleTable("Order Id","Product Name", "Quantity","Total Price", "Order Date");
            foreach(var o in orders)
            {
                table.AddRow(o.OrderId, o.ProductName, o.Qty, o.TotalPrice, o.OrderDate);
            }
            table.Write();
        }
        public async Task CancleOrder()
        {
            await ViewMyOrdersAsync();
            Console.Write("Enter the Id of the order you want to cancel: ");
            int id = InputHelper.GetInt();
            var result = await _orderService.CancelOrder(id);
            Console.WriteLine(result);
        }
    }
}
