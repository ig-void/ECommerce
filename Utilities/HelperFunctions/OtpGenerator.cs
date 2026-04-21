using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.HelperFunctions
{
    public class OtpGenerator
    {
        public static string GenerateOtp()
        {
            return new Random().Next(1000,9999).ToString();
        }
    }
}
