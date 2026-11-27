using Tyuiu.MarkovaVO.Sprint4.Task6.V22.Lib;

namespace Tyuiu.MarkovaVO.Sprint4.Task6.V22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнила: Маркова В. О | ПИНб-26-1";
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* Спринт #4                                                                   *");
            Console.WriteLine("* Тема: Класс Array                                                           *");
            Console.WriteLine("* Задание #6                                                                  *");
            Console.WriteLine("* Вариант #22                                                                 *");
            Console.WriteLine("* Выполнила: Маркова Варвара Олеговна | ПИНб-26-1                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                    *");
            Console.WriteLine("* Дан строковый массив данных [Снег, Дождь, Туман, Град, Ветер, Туча, Засуха],*");
            Console.WriteLine("* используя класс Array, выведите элементы массива, длина которых равна 4     *");
            Console.WriteLine("* символам.                                                                   *");
            Console.WriteLine("*                                                                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                            *");
            Console.WriteLine("*******************************************************************************");

            string[] array = ["Снег", "Дождь", "Туман", "Град", "Ветер", "Туча", "Засуха"];

            Console.WriteLine("Массив: ");

            for (int index = 0; index < array.Length; index++)
            {
                Console.Write($"{array[index]}\t");
            }
            Console.WriteLine();

            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                  *");
            Console.WriteLine("*******************************************************************************");

            string[] res = ds.Calculate(array);
            for (int index = 0; index < res.Length; index++)
            {
                Console.Write($"{res[index]}\t");
            }
            Console.WriteLine();
            Console.ReadKey();
        }
    }
}
