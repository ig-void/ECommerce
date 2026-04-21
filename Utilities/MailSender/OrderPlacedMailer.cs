using DataAccess.Entities;
using Shared.Constants;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Utilities.MailSender
{
    public class OrderPlacedMailer
    {
        public static async Task<string> SendMail(OrderDetialsDto order)
        {
            string htmlTemplate = $@"
                <html>
                <body >
                    <h2>Congratulations your order is places!</h2>
                    <p>Dear <b>Customer,</b>,</p>
                    <p>Thank you for Ordering from our site.</p>

                    <h3>Order detials:</h3>
                    <ul>
                        <li><b>Product Name : {order.ProductName}</b></li>
                        <li><b>Quantity : {order.Qty}</b> </li>
                        <li><b>Total Price : {order.TotalPrice}</b></li>
                        <li><b>Order Data: {order.OrderDate}</b></li>
                    </ul>
                    <br/>
                    <p>Regards,<br/>Team</p>
                </body>
                </html>";
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("anubhav.step2gen@gmail.com");
                mail.To.Add(order.Email);
                mail.Subject = "Order Placed Successfull!";
                mail.Body = htmlTemplate;
                mail.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("anubhav.step2gen@gmail.com", "blzw knqs jpzs slqi");
                smtp.EnableSsl = true;

                await smtp.SendMailAsync(mail);

                return Messages.OtpSent ;
            }
            catch (Exception ex)
            {
                return " Error: " + ex.Message;
            }
        }
    }
}
