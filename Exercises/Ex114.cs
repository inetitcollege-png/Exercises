using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercises
{
    public class Ex114
    {
        public void Test()
        {
            int oranges = Wrapper.GetNum("Number of oranges purchased :");
            int packSize = Wrapper.GetNum("Pack size : ");
            //
            int packs = oranges / packSize;
            int pc = oranges % packSize;
            //
            Console.WriteLine($"Packs = {packs}, Left out={pc}");

        }
        
    }
}
