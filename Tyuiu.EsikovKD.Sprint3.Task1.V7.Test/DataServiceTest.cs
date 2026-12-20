using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.EsikovKD.Sprint3.Task1.V7.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task1.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            double res = ds.GetMultiplySeries(0.25, 1, 9);
            double wait = -0.93;
            Assert.AreEqual(wait, res);
        }
    }
}
