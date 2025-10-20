using System;

namespace Lab4_Extra2
{
    internal class Program
    {
        public static double f(double x)
        {
            return x * x - 5;
        }

        static void Main(string[] args)
        {
            double xStart = -10, xEnd = 10, step = 1.0;

            Console.WriteLine("Табулювання функції f(x) = x^2 - 5");
            Console.WriteLine(" x\t f(x)");

            double prevX = xStart;
            double prevY = f(prevX);

            for (double x = xStart + step; x <= xEnd; x += step)
            {
                double y = f(x);
                Console.WriteLine($"{x,5:F2}\t{y,10:F4}");

                if (prevY * y < 0)
                    Console.WriteLine($">>> Можливий корінь на інтервалі [{prevX}; {x}]");

                prevX = x;
                prevY = y;
            }

            Console.ReadLine();
        }
    }
}
