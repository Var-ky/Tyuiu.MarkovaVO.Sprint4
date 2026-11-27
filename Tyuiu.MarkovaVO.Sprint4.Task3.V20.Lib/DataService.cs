using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.MarkovaVO.Sprint4.Task3.V20.Lib
{
    public class DataService : ISprint4Task3V20
    {
        public int Calculate(int[,] array)
        {
            int rows = array.GetUpperBound(0) + 1;
            int columns = array.Length / rows;

            int min = array[0,0];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if ((j==0) && min > array[i,j])
                    {
                        min = array[i,j];
                    }

                }
            }
            return min;
        }
    }
}
