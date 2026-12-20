using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.EsikovKD.Sprint3.Task6.V6.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task6.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int res = ds.GetSumTheDivisors(16, 24);
            int wait = 11;
            Assert.AreEqual(wait, res);
        }
    }
}
