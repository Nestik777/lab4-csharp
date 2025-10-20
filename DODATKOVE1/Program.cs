using System;

namespace Lab4_Extra1
{
    internal class Program
    {
        public static double f(double x)
        {
            return x * x - 4; // f(x) = x² - 4
        }

        public static double fp(double x)
        {
            return 2 * x; // f'(x)
        }

        public static double f2p(double x)
        {
            return 2; // f''(x)
        }

        // === МЕТОД ДІЛЕННЯ НАВПІЛ ===
        public static void Bisection(double a, double b, double Eps)
        {
            int Lich = 0;
            double c;

            if (f(a) * f(b) > 0)
            {
                Console.WriteLine("На заданому інтервалі кореня немає!");
                return;
            }

            while (Math.Abs(b - a) > Eps)
            {
                c = (a + b) / 2;
                Lich++;

                if (Math.Abs(f(c)) < Eps)
                {
                    Console.WriteLine($"\n[МДН] x = {c:F6}, Lich = {Lich}");
                    return;
                }
                else if (f(a) * f(c) < 0)
                    b = c;
                else
                    a = c;
            }

            Console.WriteLine($"\n[МДН] x = {(a + b) / 2:F6}, Lich = {Lich}");
        }

        // === МЕТОД НЬЮТОНА ===
        public static void Newton(double a, double b, double Eps, int Kmax)
        {
            double x = b, Dx;
            int i;

            if (f(x) * f2p(x) < 0)
                x = a;

            if (f(x) * f2p(x) <= 0)
            {
                Console.WriteLine("Для цього рівняння збіжність не гарантується!");
                return;
            }

            for (i = 1; i <= Kmax; i++)
            {
                Dx = f(x) / fp(x);
                x = x - Dx;

                if (Math.Abs(Dx) < Eps)
                {
                    Console.WriteLine($"\n[МН] x = {x:F6}, ітерацій = {i}");
                    return;
                }
            }

            Console.WriteLine("\n[МН] За задану кількість ітерацій корінь не знайдено.");
        }

        // === ГОЛОВНА ПРОГРАМА ===
        static void Main(string[] args)
        {
            Console.WriteLine("Оберіть метод:");
            Console.WriteLine("1 - Метод ділення навпіл (МДН)");
            Console.WriteLine("2 - Метод Ньютона (МН)");
            Console.Write("Ваш вибір: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("\nВведіть a, b, Eps:");
                double a = Convert.ToDouble(Console.ReadLine());
                double b = Convert.ToDouble(Console.ReadLine());
                double Eps = Convert.ToDouble(Console.ReadLine());

                Bisection(a, b, Eps);
            }
            else if (choice == 2)
            {
                Console.WriteLine("\nВведіть a, b, Eps, Kmax:");
                double a = Convert.ToDouble(Console.ReadLine());
                double b = Convert.ToDouble(Console.ReadLine());
                double Eps = Convert.ToDouble(Console.ReadLine());
                int Kmax = Convert.ToInt32(Console.ReadLine());

                Newton(a, b, Eps, Kmax);
            }
            else
            {
                Console.WriteLine("Невірний вибір методу!");
            }

            Console.WriteLine("\nНатисніть Enter для завершення...");
            Console.ReadLine();
        }
    }
}
