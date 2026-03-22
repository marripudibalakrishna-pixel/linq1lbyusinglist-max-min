using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace linq1lbyusinglist
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>() { 1, 2, 3, 4, 5};
            var result = list.Where(a => a > 2);
            foreach(var item in result)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("maximum");

            //maximum number
            int maximum = list.Max();
            Console.WriteLine(maximum);

            Console.WriteLine("minimum");

            int minimum = list.Min();
            Console.WriteLine(minimum);


            List<string> list1 = new List<string>() { "bala", "hari", "krihna" };
            var result1 = list1.Where(b => b.Length > 2);
            foreach (var item1 in result1)
            {
                Console.WriteLine(item1);
            }
        }
    }
}
