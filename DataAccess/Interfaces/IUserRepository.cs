using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Interfaces
{
    public interface IUserRepository
    {
        public Task<User> GetUserByMailIdAsync(string email);
        public Task AddUserAsync (User user);
        public Task SaveAsync();
    }
}
