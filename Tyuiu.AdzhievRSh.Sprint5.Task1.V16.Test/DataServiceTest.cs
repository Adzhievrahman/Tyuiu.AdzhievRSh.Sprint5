using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AdzhievRSh.Sprint5.Task1.V16.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task1.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ProcessData_ReturnsExpectedResult()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(-1, 1);
            CollectionAssert.AreEqual(new[] { "0,65", "0,00", "-0,65" }, File.ReadAllLines(path));
        }
    }
}
