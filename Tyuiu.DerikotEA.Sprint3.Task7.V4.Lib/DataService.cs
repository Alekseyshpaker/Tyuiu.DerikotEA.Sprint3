using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.DerikotEA.Sprint3.Task7.V4.Lib
{
    public class DataService : ISprint3Task7V4
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = Math.Cos(x) + x;
                if (denom == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = ((2 * x + 6) / denom) - 3;
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}
