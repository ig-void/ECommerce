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
    public class OtpMailSender
    {
        public static async Task<string> SendMailAsync(string otp, OrderDetialsDto order)
        {
            string html = $@"
                            <html>
                            <body >
                                <h1> Your Otp to place order is : </h1>
                                <h1> {otp} </h1>
                            </body<
                            </html>";
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("anubhav.step2gen@gmail.com");
                mail.To.Add(order.Email);
                mail.Subject = "Order Placed Successfull!";
                mail.Body = html;
                mail.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("anubhav.step2gen@gmail.com", "blzw knqs jpzs slqi");
                smtp.EnableSsl = true;

                await smtp.SendMailAsync(mail);

                return Messages.EmailSend;
            }
            catch (Exception ex)
            {
                return " Error: " + ex.Message;
            }
        }
    }
}
