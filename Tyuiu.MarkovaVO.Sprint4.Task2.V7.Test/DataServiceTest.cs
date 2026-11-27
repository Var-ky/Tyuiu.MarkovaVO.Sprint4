using Tyuiu.MarkovaVO.Sprint4.Task2.V7.Lib;

namespace Tyuiu.MarkovaVO.Sprint4.Task2.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[] array = { 8, 4, 7, 5, 9, 7, 4, 7, 5, 7, 6, 7 };
            int wait = 22;
            int res = ds.Calculate(array);
            Assert.AreEqual(wait, res);
        }
    }
}
