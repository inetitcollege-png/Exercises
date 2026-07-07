using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercises
{
    public class PigLatin
    {
        public void Test()
        {
            string s = Wrapper.GetString("Enter a  word to Pig Latin :");
            string ret = ToPigLatin(s);
            Console.WriteLine(ret);
        }
        private string ToPigLatin(string s)
        {
            if (String.IsNullOrWhiteSpace(s))
            {
                return "";
            }
            if ( s.Length <= 1)
            {
                return $"{s}ay";
            }
            string s1 = s.Substring(0, 1);
            string s2= s.Substring(1);
            return $"{s2}{s1}ay";
        }
    }
}
