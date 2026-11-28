using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ShatalovAE.Sprint4.Task6.V10.Lib;

namespace Tyuiu.ShatalovAE.Sprint4.Task6.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            string[] array = { "Театр", "Кино", "Музей", "Парк", "Зоопарк", "Концерт", "Выставка" };
            string[] res = ds.Calculate(array);
            string[] wait = { "Театр", "Кино", "Музей", "Парк" };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
