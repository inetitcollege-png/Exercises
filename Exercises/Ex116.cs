using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercises
{
    public class Ex116
    {
        public void Test()
        {
            // get inout
            int inch = Wrapper.GetNum("Enter number of inches :");
            //
            (int f, int r) = Calcuate(inch);
            //
            Console.WriteLine($"Feet = {f}, Inches = {r}");

        }
        private (int, int) Calcuate(int inches)
        {
            int f = inches / 12;
            int inch = inches % 12;
            return (f, inch);
        }
    }
}
