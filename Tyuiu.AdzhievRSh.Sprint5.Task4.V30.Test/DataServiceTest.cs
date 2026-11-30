using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AdzhievRSh.Sprint5.Task4.V30.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task4.V30.Test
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
                File.WriteAllText(path, "1");
                Assert.AreEqual(1.473, ds.LoadFromDataFile(path), 0.000001);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
