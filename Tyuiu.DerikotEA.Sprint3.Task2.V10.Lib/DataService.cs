using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.DerikotEA.Sprint3.Task2.V10.Lib
{
    public class DataService : ISprint3Task2V10
    {
        public double GetMultiplySeries(int value, int startValue, int stopValue)
        {
            double multSeries = 1;
            int k = startValue;
            do
            {
                multSeries *= Math.Pow(value, k) + (1.0 / (k + 1));
                k++;
            }
            while (k <= stopValue);

            return Math.Round(multSeries, 3);
        }
    }
}
