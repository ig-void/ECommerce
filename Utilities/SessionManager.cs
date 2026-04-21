using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Utilities
{
    public class SessionManager
    {
        public static User CurrentUser { get; private set; }
        public static void Login(User user)
        {
            CurrentUser = user;
        }
         public static void Logout()
        {
            CurrentUser = null;
        }
        public static bool IsLoggedIn()
        {
            return CurrentUser != null;
        }
        public static bool isAdmin() => CurrentUser?.IsAdmin ?? false;
    }
}
