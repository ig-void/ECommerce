using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos
{
    public class OrderDetialsDto
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }
        public string ProductName { get; set; }
        public int Qty { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
    }
}
