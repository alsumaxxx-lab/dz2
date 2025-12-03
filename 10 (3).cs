using System;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] massiv = new int[10];
            int count = 0;
            for (int i = 1; i <= 12; i++)
            {
                if (count == massiv.Length)
                {
                    int[] newmassiv = new int[massiv.Length * 2];
                    for (int j = 0; j < massiv.Length; j++)
                    {
                        newmassiv[j] = massiv[j];
                    }
                     massiv= newmassiv;
                }
                massiv[count] = i;
                count++;
                Console.WriteLine($"Добавлен элемент: {i}, count: {count}, вместимость: {massiv.Length}");
            }
            Console.WriteLine("Содержимое массива:");
            for (int i = 0; i < count; i++)
            {
                Console.Write(massiv[i] + " ");
            }
            Console.WriteLine();
        }
    }
}
