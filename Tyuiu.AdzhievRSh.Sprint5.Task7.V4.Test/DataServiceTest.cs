using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AdzhievRSh.Sprint5.Task7.V4.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task7.V4.Test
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
                File.WriteAllText(path, "Ёж и ёлка. X7!");
                string outputPath = ds.LoadDataAndSave(path);
                Assert.AreEqual("OutPutDataFileTask7V4.txt", Path.GetFileName(outputPath));
                Assert.AreEqual("## # ####. X7!", File.ReadAllText(outputPath));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
