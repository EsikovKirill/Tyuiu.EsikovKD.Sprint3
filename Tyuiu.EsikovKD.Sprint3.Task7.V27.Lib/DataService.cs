using System;
using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.EsikovKD.Sprint3.Task7.V27.Lib
{
    public class DataService : ISprint3Task7V27
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double y;
                if (x + 1 == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Cos(x) / (x + 1) - Math.Cos(x) * 1.3 + 3 * x;
                }
                valueArray[index] = Math.Round(y, 2);
                index++;
            }
            return valueArray;
        }
    }
}
