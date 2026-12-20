using System;
using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.EsikovKD.Sprint3.Task2.V15.Lib
{
    public class DataService : ISprint3Task2V15
    {
        public double GetSumSeries(double value, int startValue, int stopValue)
        {
            double res = 0;
            int k = startValue;
            do
            {
                res += (Math.Pow(value, k) + 0.5) * Math.Cos(k);
                k++;
            }
            while (k <= stopValue);
            res = Math.Round(res, 3);
            return res;
        }
    }
}
