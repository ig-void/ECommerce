using Microsoft.Extensions.Options;
using Shared.Constants;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Buisness.Validator
{
    public class EmailValidator
    {
        private readonly static Regex _regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        public static string ValidateEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return Messages.EmptyEmail;
            }
            if (!_regex.IsMatch(email)) return Messages.InvalidEmail;
            return null;
        }
        public static string validatePass(string pass)
        {
            if(string.IsNullOrEmpty(pass))
            {
                return Messages.EmptyPass;
            }
            return null;
        }
    }
}
