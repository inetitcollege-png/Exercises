using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercises
{
    public  class Ex115
    {
        public void Test()
        {
            int A, B, C;
            (A, B, C) = GetInput();
            //
            int ret = Calculate(A, B, C);
            //
            Console.WriteLine($"Result = {ret}");
        }
        private (int, int, int)  GetInput()
        {
            int A = Wrapper.GetNum("A = ");
            int B = Wrapper.GetNum("B =");
            int C = Wrapper.GetNum("C = ");
            return (A, B, C);
        }
        private int Calculate(int a, int b, int c)
        {
            return (4 * a * a * b) / c;
        }
    }
}
