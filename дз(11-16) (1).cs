using System;

namespace _10_16
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("задание 11");
            //11
            Console.Write("Введите длину массива: ");
            int length = int.Parse(Console.ReadLine());
            int[] ages = new int[length];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < length; i++)
            {
                ages[i] = int.Parse(Console.ReadLine());
            }
            int[] ages2 = new int[length - 1];

            Console.WriteLine("Введите индекс который хотите удалить");
            int deletedIndex = int.Parse(Console.ReadLine());
            int j = 0;
            for (int i = 0; i < length; i++)
            {
                if (i != deletedIndex)
                {
                    ages2[j] = ages[i];
                    j++;
                }
            }
            ages = ages2;
            for (int i = 0; i < ages.Length; i++)
            {
                Console.Write(ages[i] + " ");
            }
            Console.WriteLine();


            Console.WriteLine("задание 12");
            //12
            Console.Write("Введите длину массива: ");
            int len = int.Parse(Console.ReadLine());
            int[] age = new int[len];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < len; i++)
            {
                age[i] = int.Parse(Console.ReadLine());
            }
            int[] age2 = new int[len - 1];

            Console.WriteLine("Введите индекс который хотите удалить");
            int deletedInd = int.Parse(Console.ReadLine());

            for (int i = 0; i < len - 1; i++)
            {
                if (i != deletedInd)
                {
                    age2[i] = age[i];

                }
                else
                {
                    age2[i] = age[age.Length - 1];
                }
            }
            age = age2;
            for (int i = 0; i < age.Length; i++)
            {
                Console.Write(age[i] + " ");
            }
            Console.WriteLine();


            Console.WriteLine("задание 13");
            //13
            Console.Write("Введите длину массива: ");
            int l = int.Parse(Console.ReadLine());
            int[] masiv = new int[l];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < l; i++)
            {
                masiv[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Введите значение x");
            int x = int.Parse(Console.ReadLine());
            int k = 0;
            for (int i = 0; i < masiv.Length; i++)
            {
                if (masiv[i] != x)
                {
                    k++;
                }
            }
            int[] newmasiv = new int[k];
            int index = 0;
            for (int i = 0; i < masiv.Length; i++)
            {
                if (masiv[i] != x)
                {
                    newmasiv[index++] = masiv[i];
                }
            }
            for (int i = 0; i < newmasiv.Length; i++)
            {
                Console.Write(newmasiv[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("задание 14");
            ////14
            Console.Write("Введите длину массива: ");
            int dlina = int.Parse(Console.ReadLine());
            int[] array = new int[dlina];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < dlina; i++)
            {
                array[i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < array.Length / 2; i++)
            {
                int temp = array[i];
                array[i] = array[array.Length - 1 - i];
                array[array.Length - 1 - i] = temp;
            }
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("задание 15");
            //15
            Console.Write("Введите длину массива: ");
            int dlin = int.Parse(Console.ReadLine());
            int[] massiv = new int[dlin];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < dlin; i++)
            {
                massiv[i] = int.Parse(Console.ReadLine());
            }
            int mid = massiv.Length / 2;
            for (int i = 0; i < mid; i++)
            {
                if (massiv[i] != massiv[massiv.Length - 1 - i])
                {
                    Console.WriteLine("Массив не является палиндромом");
                    return;
                }
            }
            Console.WriteLine("Массив является палиндромом");
            Console.WriteLine();

            Console.WriteLine("задание 16");
            //16
            Console.Write("Введите длину массива: ");
            int leng = int.Parse(Console.ReadLine());
            int[] Masiv = new int[leng];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < leng; i++)
            {
                Masiv[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Сжатый массив:");
            int sjat = Masiv[0];
            Console.Write(sjat + " ");
            for (int i = 1; i < leng; i++)
            {
                if (Masiv[i] != sjat)
                {
                    Console.Write(Masiv[i] + " ");
                    sjat = Masiv[i];
                }
            }

        }
    }
}
