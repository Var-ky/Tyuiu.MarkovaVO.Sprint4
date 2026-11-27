using Tyuiu.MarkovaVO.Sprint4.Task6.V22.Lib;

namespace Tyuiu.MarkovaVO.Sprint4.Task6.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string[] array = ["Снег", "Дождь", "Туман", "Град", "Ветер", "Туча", "Засуха"];
            string[] wait = ["Снег", "Град", "Туча"];
            string[] res = ds.Calculate(array);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
