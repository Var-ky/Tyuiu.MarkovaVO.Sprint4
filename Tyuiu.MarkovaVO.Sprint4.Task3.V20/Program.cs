using Tyuiu.MarkovaVO.Sprint4.Task3.V20.Lib;

namespace Tyuiu.MarkovaVO.Sprint4.Task3.V20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #4 | Выполнила: Маркова В. О | ПИНб-26-1";
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* Спринт #4                                                                   *");
            Console.WriteLine("* Тема: Двумерные массивы. (статический ввод)                                 *");
            Console.WriteLine("* Задание #3                                                                  *");
            Console.WriteLine("* Вариант #20                                                                 *");
            Console.WriteLine("* Выполнила: Маркова Варвара Олеговна | ПИНб-26-1                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                    *");
            Console.WriteLine("* Дан двумерный целочисленный массив 5 на 5 элементов, заполненный            *");
            Console.WriteLine("* статическими значениями в диапазоне от 3 до 8. Найдите минимальный элемент  *");
            Console.WriteLine("* в первом столбце массива.                                                   *");
            Console.WriteLine("*                                                                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                            *");
            Console.WriteLine("*******************************************************************************");

            int[,] array = new int[5, 5] { {8, 7, 7, 8, 5},
                                           {4, 3, 5, 3, 6},
                                           {5, 3, 8, 6, 3},
                                           {6, 3, 8, 5, 4},
                                           {3, 6, 8, 3, 4} };

            int rows = array.GetUpperBound(0) + 1;
            int columns = array.Length / rows;


            Console.WriteLine("Массив:");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"{array[i, j]}\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                  *");
            Console.WriteLine("*******************************************************************************");

            Console.Write("Минимальный элемент в первом столбце массива: ");

            int res = ds.Calculate(array);
            Console.WriteLine(res);


            Console.ReadKey();
        }
    }
}
