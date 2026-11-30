using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AdzhievRSh.Sprint5.Task2.V14.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task2.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ProcessData_ReturnsExpectedResult()
        {
            DataService ds = new DataService();
            int[,] matrix = { { -3, -6, -3 }, { 6, 8, 3 }, { -6, 0, 5 } };
            string path = ds.SaveToFileTextData(matrix);

            CollectionAssert.AreEqual(new[] { "0;0;0", "1;1;1", "0;0;1" }, File.ReadAllLines(path));
        }
    }
}
