using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finding_Armstrong_Number
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
                int n;
                int number;
                int rem = 0; double sum = 0; double result = 0;
                Console.Write("Enter a number of digits whom armstrong you want to find: ");
                n = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("enter the number:");
                number = Convert.ToInt32(Console.ReadLine());
                int original = number;
                for (int i = 0; i < n; i++)
                {
                    rem = number % 10;
                    result = Math.Pow(rem, n);
                    sum += result;
                    number /= 10;
                }
                if (original == sum)
                {
                    Console.WriteLine(original + " is armstrong");
                }
                else
                {
                    Console.WriteLine(original + " is not armstrong");
                }

            }
        }
    }

