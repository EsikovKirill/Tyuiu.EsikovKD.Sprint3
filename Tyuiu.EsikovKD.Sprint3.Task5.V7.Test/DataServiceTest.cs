using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.EsikovKD.Sprint3.Task5.V7.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task5.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            double res = ds.GetSumSumSeries(5, 1, 1, 3, 10);
            double wait = 130.917;
            Assert.AreEqual(wait, res);
        }
    }
}
