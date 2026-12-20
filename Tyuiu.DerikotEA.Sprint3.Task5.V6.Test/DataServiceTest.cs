using Tyuiu.DerikotEA.Sprint3.Task5.V6.Lib;

namespace Tyuiu.DerikotEA.Sprint3.Task5.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumSumSeries()
        {
            DataService ds = new DataService();
            int startValue1 = 1;
            int stopValue1 = 3;
            int startValue2 = 1;
            int stopValue2 = 10;
            double res = ds.GetSumSumSeries(startValue1, startValue2, stopValue1, stopValue2);
            Assert.AreEqual(40.917, res);
        }
    }
}
