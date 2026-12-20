using Tyuiu.DerikotEA.Sprint3.Task7.V4.Lib;

namespace Tyuiu.DerikotEA.Sprint3.Task7.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double[] valueWaitArray = new double[11]
            {
                -2.15, -2.57, -3.00, -3.83, -11.70, 3.00, 2.19, 3.31, 2.97, 1.18, 0.03
            };

            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}
