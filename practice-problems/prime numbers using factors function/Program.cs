using System;
namespace prime_numbers_using_factors_function
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter the start of the range between which you want to find prime numbers:");
            int start = int.Parse(Console.ReadLine());
            Console.Write("enter the end of the range between which you want to find prime numbers:");
            int end = int.Parse(Console.ReadLine());
            for (int i = start; i <= end; i++)
            {
                int factors_count = new Program().factors(i, 1, i);
                if (factors_count == 2)
                {
                    Console.WriteLine(i);
                }
            }
        }
          
        int factors(int n,int start,int end)
        {
            int count = 0;
            for (int i = start; i <= end; i++)
            {
                if (n % i == 0)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
