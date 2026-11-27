using Tyuiu.MarkovaVO.Sprint4.Task0.V12.Lib;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tyuiu.MarkovaVO.Sprint4.Task0.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int [] array = { 4, 6, 2, 8, 4, 5, 6, 9, 8, 7 };
            int wait = 73728;
            int res = ds.GetMultEvenArrEl(array);
            Assert.AreEqual(wait, res);
        }
    }
}
