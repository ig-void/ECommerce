using Buisness.Interfaces;
using Buisness.Services;
using Shared.Constants;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace UI.Views
{
    public class AuthView
    {
       private readonly IUserServices _userService;
        public AuthView()
        {
            _userService = new UserServices();
        }
        public async Task Login()
        {
            Console.WriteLine("Enter detials to Login: ");
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();
            Console.Write("Enter Passwrod: ");
            string password = Console.ReadLine();
            var result = await _userService.Login(email, password);        
            Console.WriteLine(result);
        }
        public async Task Register()
        {
            Console.WriteLine("Enter detials to register :");
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();
            Console.Write("Enter Passwrod: ");
            string password = Console.ReadLine();
            var result = await _userService.Register(email, password);
            Console.WriteLine(result);
        }
    }
}
