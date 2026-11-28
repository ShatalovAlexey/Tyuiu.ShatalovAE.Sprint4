using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ShatalovAE.Sprint4.Task3.V5.Lib;

namespace Tyuiu.ShatalovAE.Sprint4.Task3.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[,] array = new int[5, 5]
            {
                { 3, 4, 8, 6, 3 },
                { 9, 9, 3, 6, 9 },
                { 5, 6, 7, 2, 3 },
                { 3, 6, 2, 3, 8 },
                { 5, 7, 2, 6, 4 }
            };
            int res = ds.Calculate(array);
            int wait = 25;
            Assert.AreEqual(wait, res);
        }
    }
}
