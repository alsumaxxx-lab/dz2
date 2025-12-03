using System;

namespace дз
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            int a;
            Console.WriteLine("Введите число");
            string n = Console.ReadLine();
            a = int.Parse(n);
            Console.WriteLine(100 + a);
            Console.WriteLine();




            //2
            double resd = (double)7 / 2;
            int resi = (int)(7.0 / 2);
            if (resd > resi)
            {
                Console.WriteLine($"double(7/2)={resd} > (int)(7.0/2)={resi}");
            }
            else if (resi > resd)
            {
                Console.WriteLine($"double(7/2)={resd} < (int)(7.0/2)={resi}");
            }
            else
            {
                Console.WriteLine("равны");
            }
            Console.WriteLine();

            //3
            Console.WriteLine("Введите число");
            string e = Console.ReadLine();
            if (int.TryParse(e, out int number))
            {
                Console.WriteLine($"квадрат числа = {number * number}");
            }
            else
            {
                Console.WriteLine("Ошибка ввода");
            }
            Console.WriteLine();

            //4
            Console.WriteLine("Введите дробное число");
            string drob = Console.ReadLine();
            if (double.TryParse(drob, out double newnumb))
            {
                int intnumb = (int)newnumb;
                Console.WriteLine($"исходное число = {drob}");
                Console.WriteLine($"измененное число = {intnumb}");
            }
        }
    }
}
