using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Twoarraiesareequal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of array:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] a = new int[n];
            Console.WriteLine("Enter element:");
            for (int i = 0; i < n; i++)
            {
                a[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Enter the size of array:");
            int x = Convert.ToInt32(Console.ReadLine());
            int[] b = new int[x];
            Console.WriteLine("Enter element:");
            for (int i = 0; i < x; i++)
            {
                b[i] = Convert.ToInt32(Console.ReadLine());
            }

            bool isequal = true;
            if (a.Length != b.Length)
                isequal = false;
            else
            {
                for (int i = 0; i < n; i++)
                {
                    if (a[i] != b[i])
                    {
                        isequal = false;
                        break;
                    }
                }
            }
            Console.WriteLine(isequal ? "Arrays are equal" : "Arrays are not equal");
        }
    }
}
