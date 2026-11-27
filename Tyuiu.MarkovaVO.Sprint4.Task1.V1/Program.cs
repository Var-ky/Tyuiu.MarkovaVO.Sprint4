using Tyuiu.MarkovaVO.Sprint4.Task1.V1.Lib;

namespace Tyuiu.MarkovaVO.Sprint4.Task1.V1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнила: Маркова В. О | ПИНб-26-1";
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* Спринт #4                                                                   *");
            Console.WriteLine("* Тема:  Одномерные массивы (генератор случайных чисел)                       *");
            Console.WriteLine("* Задание #1                                                                  *");
            Console.WriteLine("* Вариант #1                                                                  *");
            Console.WriteLine("* Выполнила: Маркова Варвара Олеговна | ПИНб-26-1                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                    *");
            Console.WriteLine("* Дан одномерный целочисленный массив на 10 элементов заполненный значениями  *");
            Console.WriteLine("* с клавиатуры в диапазоне от 0 до 9 подсчитать сумму четных элементов        *");
            Console.WriteLine("* массива. С клавиатуры: 8, 2, 7, 5, 0, 7, 4, 7, 5, 7                         *");
            Console.WriteLine("*                                                                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                            *");
            Console.WriteLine("*******************************************************************************");

            int len;
            Console.Write("Введите длину массива: ");
            len = Convert.ToInt32(Console.ReadLine());
            
            int[] array = new int [len];

            for (int i = 0; i < len; i++)
            {
                Console.Write("Введите значение " + i + " элемента массива: ");
                array[i] = Convert.ToInt32(Console.ReadLine());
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

            Console.WriteLine("Сумма четных элементов массива:");

            int res = ds.Calculate(array);
            Console.WriteLine(res);


            Console.ReadKey();
        }
    }
}
