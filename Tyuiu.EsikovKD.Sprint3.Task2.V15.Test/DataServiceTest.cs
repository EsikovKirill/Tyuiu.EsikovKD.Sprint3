using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.EsikovKD.Sprint3.Task2.V15.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task2.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            double res = ds.GetSumSeries(0.5, 1, 20);
            double wait = 0.298;
            Assert.AreEqual(wait, res);
        }
    }
}
