using Microsoft.ApplicationInsights;
using Tyuiu.MarkovaVO.Sprint4.Task7.V12.Lib;

namespace Tyuiu.MarkovaVO.Sprint4.Task7.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string value = "658932125478";
            int n = 3;
            int m = 4;
            int wait = 30;
            int res = ds.Calculate( n, m, value);
            Assert.AreEqual(wait, res);
        }
    }
}
