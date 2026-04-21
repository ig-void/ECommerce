using Shared.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.HelperFunctions
{
    public class InputHelper
    {
        public static int GetInt()
        {
            int value;
            while(!int.TryParse(Console.ReadLine(),out value))
            {
                Console.WriteLine(Messages.InvalidId);
            }
            return value;
        }
        public static decimal GetDecimal()
        {
            decimal value;
            while (!decimal.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine(Messages.InvalidId);
            }
            return value;
        }
    }
}
