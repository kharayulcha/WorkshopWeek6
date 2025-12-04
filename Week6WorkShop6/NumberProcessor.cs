using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week6WorkShop6
{
    internal class NumberProcessor
    {
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (int number in numbers)
            {
                if (condition(number))
                {
                    Console.WriteLine(number);
                }
            }
        }
    }
}
