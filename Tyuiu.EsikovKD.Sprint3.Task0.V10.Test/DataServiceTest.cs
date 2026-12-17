using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint3.Task0.V10.Lib;

namespace Tyuiu.EsikovKD.Sprint3.Task0.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckGetMultiplySeriesValid()
        {
            DataService ds = new DataService();
            double res = ds.GetMultiplySeries(5, 1, 5);
            Assert.AreEqual(0.033, res);
        }
    }
}