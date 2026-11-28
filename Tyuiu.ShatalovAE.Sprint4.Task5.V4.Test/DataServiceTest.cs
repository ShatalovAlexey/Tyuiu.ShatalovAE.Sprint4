using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ShatalovAE.Sprint4.Task5.V4.Lib;

namespace Tyuiu.ShatalovAE.Sprint4.Task5.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                { -4,  2,  0,  5, -1 },
                {  3, -2,  6, -3,  1 },
                {  0,  4, -4,  2,  5 },
                { -1, -3,  1,  0,  6 },
                {  2, -2,  3, -4,  4 }
            };

            int res = ds.Calculate(matrix);
            int wait = 13;
            Assert.AreEqual(wait, res);
        }
    }
}
