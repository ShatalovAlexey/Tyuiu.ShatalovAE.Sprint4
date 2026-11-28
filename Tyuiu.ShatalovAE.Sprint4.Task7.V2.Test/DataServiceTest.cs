using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ShatalovAE.Sprint4.Task7.V2.Lib;

namespace Tyuiu.ShatalovAE.Sprint4.Task7.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int n = 3;
            int m = 4;
            string str = "597643158942";
            int res = ds.Calculate(n, m, str);
            int wait = 39;
            Assert.AreEqual(wait, res);
        }
    }
}
