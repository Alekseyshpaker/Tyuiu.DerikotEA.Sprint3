using Tyuiu.DerikotEA.Sprint3.Task1.V22.Lib;

namespace Tyuiu.DerikotEA.Sprint3.Task1.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumSeries()
        {
            DataService ds = new DataService();
            double value = 1.5;
            int startValue = 1;
            int stopValue = 20;
            double res = ds.GetSumSeries(value, startValue, stopValue);
            Assert.AreEqual(3551.835, res);
        }
    }
}
