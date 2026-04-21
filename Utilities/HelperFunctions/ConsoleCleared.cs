using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.HelperFunctions
{
    public class ConsoleCleared
    {
        public static void ConsoleCleaner()
        {
            Console.Write("Enter anu key to continue: ");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
