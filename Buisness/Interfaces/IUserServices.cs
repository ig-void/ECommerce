using System;
using System.Collections.Generic;
using System.Text;

namespace Buisness.Interfaces
{
    public interface IUserServices
    {
        public Task<string> Login(string email, string password);
        public Task<string> Register (string email, string password);
    }
}
