using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.EsikovKD.Sprint3.Task3.V23.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task3.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            string res = ds.ReplaceCharOnNum("fdsst siu vsrs", 's', '8');
            string wait = "fd88t 8iu v8r8";
            Assert.AreEqual(wait, res);
        }
    }
}
