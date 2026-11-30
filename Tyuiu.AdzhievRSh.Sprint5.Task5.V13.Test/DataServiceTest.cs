using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AdzhievRSh.Sprint5.Task5.V13.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task5.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ProcessData_ReturnsExpectedResult()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "-2\n-1,5\n0,5\n1,5\n3");
                Assert.AreEqual(0.167, ds.LoadFromDataFile(path), 0.000001);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
