using Buisness.Interfaces;
using Buisness.Validator;
using DataAccess.Entities;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using Shared.Constants;
using System;
using System.Collections.Generic;
using System.Text;
using Utilities;

namespace Buisness.Services
{
    public class UserServices : IUserServices
    {
        private readonly IUserRepository _userRepo;
        public UserServices() 
        {
            _userRepo = new UserRepository();
        }

        public async Task<string> Login(string email, string password)
        {
            var validateMail =  EmailValidator.ValidateEmail(email);
            if(validateMail != null)
            {
                return validateMail;
            }
            var existing = await _userRepo.GetUserByMailIdAsync(email);
            if(existing == null) return Messages.UserNotFound;
            while (existing.Password != password || EmailValidator.validatePass(password)!= null)
            {
                if (existing.Password != password)
                    Console.WriteLine("Incorrect Password Please try again: ");
                else Console.WriteLine(Messages.EmptyPass);
                password = Console.ReadLine();
            }
            SessionManager.Login(existing);
            return Messages.UserLoggedIn;
        }

        public async Task<string> Register(string email, string password)
        {
            var validateMail = EmailValidator.ValidateEmail(email);
            if (validateMail != null)
            {
                return validateMail;
            }
            while (EmailValidator.validatePass(password) != null)
            {
                Console.WriteLine("Please enter valid password");
                password = Console.ReadLine();
            }
            var existing = await _userRepo.GetUserByMailIdAsync(email);
            if (existing != null) return Messages.UserExisting;
            User user = new User
            {
                Email = email,
                Password = password,
                IsAdmin = false
            };
            await _userRepo.AddUserAsync(user);
            return Messages.UserRegistered;
        }
    }
}
