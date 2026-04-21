using DataAccess.Entities;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Buisness.Interfaces
{
    public interface IOrderService
    {
        Task<string> PlaceOrderAsync(int prodId ,int quantity);
        Task<List<OrderDetialsDto>> GetMyOrders();
        Task<string> CancelOrder(int orderId);
        Task<List<OrderDetialsDto>> GetAllOrdersAsync();
    }
}
