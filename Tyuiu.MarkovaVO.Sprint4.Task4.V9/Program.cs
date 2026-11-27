using System.Data;
using Tyuiu.MarkovaVO.Sprint4.Task4.V9.Lib;

namespace Tyuiu.MarkovaVO.Sprint4.Task4.V9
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
            Console.WriteLine("* Задание #4                                                                  *");
            Console.WriteLine("* Вариант #9                                                                  *");
            Console.WriteLine("* Выполнила: Маркова Варвара Олеговна | ПИНб-26-1                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                    *");
            Console.WriteLine("* Дан двумерный целочисленный массив 5 на 5 элементов, заполненный            *");
            Console.WriteLine("* значениями с клавиатуры в диапазоне от 1 до 8. Найдите сумму четных         *");
            Console.WriteLine("* элементов массива.                                                          *");
            Console.WriteLine("*                                                                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                            *");
            Console.WriteLine("*******************************************************************************");

            Console.Write("Введите кол-во строк массива: ");
            int rows = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите кол-во столбцов массива: ");
            int columns = Convert.ToInt32(Console.ReadLine());

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"Введите значение элемента {i} строки, {j} столбца массива: ");
                    matrix[i,j] = Convert.ToInt32(Console.ReadLine());
                    if (matrix[i, j]<1 || matrix[i,j]>8)
                    {
                        Console.Write($"Значение {matrix[i,j]} не в диапозоне от 1 до 8");
                        Environment.Exit(0);
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            Console.WriteLine("Массив:");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"{matrix[i, j]}\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                  *");
            Console.WriteLine("*******************************************************************************");

            Console.Write("Минимальный элемент в первом столбце массива: ");

            int res = ds.Calculate(matrix);
            Console.WriteLine(res);


            Console.ReadKey();
        }
    }
}
