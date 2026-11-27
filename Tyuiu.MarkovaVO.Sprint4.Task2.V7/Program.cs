using Tyuiu.MarkovaVO.Sprint4.Task2.V7.Lib;

namespace Tyuiu.MarkovaVO.Sprint4.Task2.V7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            DataService ds = new DataService();

            Console.Title = "Спринт #4 | Выполнила: Маркова В. О | ПИНб-26-1";
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* Спринт #4                                                                   *");
            Console.WriteLine("* Тема: Одномерные массивы. (генератор случайных чисел)                       *");
            Console.WriteLine("* Задание #2                                                                  *");
            Console.WriteLine("* Вариант #7                                                                  *");
            Console.WriteLine("* Выполнила: Маркова Варвара Олеговна | ПИНб-26-1                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                    *");
            Console.WriteLine("* Дан одномерный целочисленный массив на 12 элементов заполненный случайными  *");
            Console.WriteLine("* в диапазоне от 4 до 9 подсчитать сумму четных элементов массива.            *");
            Console.WriteLine("*                                                                             *");
            Console.WriteLine("*                                                                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                            *");
            Console.WriteLine("*******************************************************************************");

            int len;
            Console.Write("Введите длину массива: ");
            len = Convert.ToInt32(Console.ReadLine());

            int[] array = new int[len];

            for (int i = 0; i < len; i++)
            {
                array[i] = rnd.Next(4,9);
            }

            Console.WriteLine("Массив:");

            for (int i = 0; i < array.Length; i++)
            {
                Console.Write($"{array[i]} ");
            }
            Console.WriteLine();

            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                  *");
            Console.WriteLine("*******************************************************************************");

            Console.Write("Сумма четных элементов массива: ");

            int res = ds.Calculate(array);
            Console.WriteLine(res);


            Console.ReadKey();
        }
    }
}
