using System;

namespace к
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //5
            Console.WriteLine("задание 5");
            int length = 5;
            int[] massiv = new int[length];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < length; i++)
            {
                massiv[i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < massiv.Length; i++)
            {
                Console.Write(massiv[i] + " ");
            }
            Console.WriteLine();





            //6
            Console.WriteLine("задание 6");
            int count = 0;
            for (int i = 0; i < massiv.Length; i++)
            {
                if (massiv[i] % 2 == 0)
                {
                    count++;
                }
            }
            Console.WriteLine($"количество четных чисел = {count}");
            Console.WriteLine();


            //7
            Console.WriteLine("задание 7");
            float ssum = 0;
            float arif = 0;
            for (int i = 0; i < massiv.Length; i++)
            {
                ssum += massiv[i];

            }
            arif = ssum / 5;
            Console.WriteLine($"сумма массива={ssum}");
            Console.WriteLine($"среднее арифметическое={arif}");
            Console.WriteLine();

            //8
            Console.WriteLine("задание 8");
            int temp = massiv[0];
            massiv[0] = massiv[4];
            massiv[4] = temp;
            for (int i = 0; i < massiv.Length; i++)
            {
                Console.Write(massiv[i] + " ");
            }
            Console.WriteLine();

            //9
            Console.WriteLine("задание 9");
            int[] Massiv = new int[5];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < Massiv.Length; i++)
            {
                Massiv[i] = int.Parse(Console.ReadLine());
            }
            int minValue = Massiv[0];
            int maxValue = Massiv[0];
            int minIndex = 0;
            int maxIndex = 0;
            for (int i = 1; i < Massiv.Length; i++)
            {
                if (minValue > Massiv[i])
                {
                    minValue = Massiv[i];
                    minIndex = i;
                }
                if (maxValue < Massiv[i])
                {
                    maxValue = Massiv[i];
                    maxIndex = i;
                }
            }
            Console.WriteLine($"минимальный элемент = {minValue}, индекс = {minIndex}");
            Console.WriteLine($"максимальный элемент = {maxValue}, индекс = {maxIndex}");
            Console.WriteLine();


        }
    }
}
