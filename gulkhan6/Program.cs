using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gulkhan6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            (int sum, int diff) Calc(int a, int b)
            {
                return (a + b, a - b);
            }

            var result = Calc(10, 7);
            Console.WriteLine(result.sum); 
            Console.WriteLine(result.diff);


        }
    }
}
