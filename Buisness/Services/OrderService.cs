using Buisness.Interfaces;
using Buisness.Mapper;
using DataAccess.Entities;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using Shared.Constants;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using Utilities;
using Utilities.HelperFunctions;
using Utilities.MailSender;

namespace Buisness.Services
{
    public class OrderService : IOrderService
    {
        IOrderRepository _orderRepo;
        IProductRepository _productRepo;
        public OrderService() {
            _orderRepo = new OrderRepository();
            _productRepo = new ProductRepository();
        }

        public async Task<string> CancelOrder(int orderId)
        {
            var order = await _orderRepo.GetOrderById(orderId);
            if(order == null) return Messages.OrderDontExist;
            order.Status = Shared.Enums.OrderStatus.Canceled;
            var product =await _productRepo.GetProductByProdIdAsync(order.ProductId);
            product.Stock += order.Quantitiy;
            await _productRepo.SaveAsync();
            await _orderRepo.SaveAsync();
            return Messages.OrderCancelled;
        }

        public async Task<List<OrderDetialsDto>> GetAllOrdersAsync()
        {
            var orders= await _orderRepo.GetAllAsync();
            return orders.Select(o => OrderDetialsMapper.ToDto(o)).ToList();
        }

        public async Task<List<OrderDetialsDto>> GetMyOrders()
        {
               var orders = await _orderRepo.GetMyOrderAsync(SessionManager.CurrentUser.Id);
               return orders.Select(o => OrderDetialsMapper.ToDto(o)).ToList();
        }

        public async Task<string> PlaceOrderAsync(int prodId, int quantity)
        {
            if (quantity <1 || quantity>5) return Messages.InvalidQuant;
            var existing = await _productRepo.GetProductByProdIdAsync(prodId);
            if (existing == null) return Messages.ProdInExist;
            if (existing.Stock < quantity) return Messages.InsufficientStock;
            Order order = new Order
            {
                UserId = SessionManager.CurrentUser.Id,
                ProductId = existing.Id,
                Quantitiy = quantity,
                TotalPrice = existing.Price * quantity,
                OrderDate = DateTime.Now,
                Status = Shared.Enums.OrderStatus.Placed,

            };
            await _orderRepo.AddAsync(order);
            var orderDetials = OrderDetialsMapper.ToDto(await _orderRepo.GetByProAndUserIdAsync(SessionManager.CurrentUser.Id, existing.Id));
            string otp = OtpGenerator.GenerateOtp();
            var otpMail = await OtpMailSender.SendMailAsync(otp, orderDetials);
            Console.WriteLine(otpMail);
            Console.WriteLine("Enter OTP: ");
            string otpI = Console.ReadLine();
            while(otpI != otp)
            {
                Console.Write("Please enter valid otp: ");
                otpI = Console.ReadLine();
            }
            var mailResult = await OrderPlacedMailer.SendMail(orderDetials);
            existing.Stock -= quantity;
            await _productRepo.SaveAsync();
            Console.WriteLine(mailResult);
            return Messages.OrderPlace;
        }
    }
}
