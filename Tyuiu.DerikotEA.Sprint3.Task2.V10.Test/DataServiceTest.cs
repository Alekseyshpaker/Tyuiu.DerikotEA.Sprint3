using Tyuiu.DerikotEA.Sprint3.Task2.V10.Lib;

namespace Tyuiu.DerikotEA.Sprint3.Task2.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultiplySeries()
        {
            DataService ds = new DataService();
            int value = 1;
            int startValue = 1;
            int stopValue = 13;
            double res = ds.GetMultiplySeries(value, startValue, stopValue);
            Assert.AreEqual(7.5, res);
        }
    }
}
