using Tyuiu.MarkovaVO.Sprint4.Task5.V4.Lib;

namespace Tyuiu.MarkovaVO.Sprint4.Task5.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5] { {-1, 2, 3, -2, 6},
                                            {-3, 3, 2, 1, 2},
                                            {1, 3, 2, -4, 1},
                                            {5, -4, 1, 5, 1},
                                            {3, 3, 4, 4, 6} };
            int wait = 20;
            int res = ds.Calculate(matrix);
            Assert.AreEqual(wait, res);
        }
    }
}
