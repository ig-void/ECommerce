using DataAccess.Entities;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Buisness.Mapper
{
    public class OrderDetialsMapper
    {
        public static OrderDetialsDto ToDto(Order order)
        {
            return new OrderDetialsDto
            {
                OrderId = order.Id,
                UserId = order.UserId,
                ProductName = order.Product.Name,
                Email = order.User.Email,
                Qty = order.Quantitiy,
                TotalPrice = order.TotalPrice,
                OrderDate = order.OrderDate,
                Status = order.Status,
            };
        }
    }
}
