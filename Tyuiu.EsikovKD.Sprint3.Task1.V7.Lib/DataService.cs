using System;
using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.EsikovKD.Sprint3.Task1.V7.Lib
{
    public class DataService : ISprint3Task1V7
    {
        public double GetMultiplySeries(double value, int startValue, int stopValue)
        {
            double res = 1;
            int k = startValue;
            while (k <= stopValue)
            {
                res *= Math.Pow(value, k) + 1;
                k++;
            }
            res *= Math.Sin(5);
            res = Math.Round(res, 3);
            return res;
        }
    }
}
