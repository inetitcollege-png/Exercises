using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercises
{
    public static class Wrapper
    {
        public static int GetNum(string msg)
        {
            int num;
            while (true)
            {
                Console.Write(msg);
                string input = Console.ReadLine();
                if (int.TryParse(input, out num))
                {
                    return num;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer.");
                }
            }
        }
        public static bool GetYesNo(string msg)
        {
            while (true)
            {
                Console.Write($"{msg}, (Yes/No)? : ");
                string input = Console.ReadLine().Trim().ToLower();
                if (input == "y" || input == "yes")
                {
                    return true;
                }
                else if (input == "n" || input == "no")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter 'y' or 'n'.");
                }
            }
        }
        public static string GetString(string msg)
        {
            while (true)
            {
                Console.Write(msg);
                string input = Console.ReadLine();
                if (!String.IsNullOrWhiteSpace(input))
                {
                    return input;
                }
            }
        }

    }
}
