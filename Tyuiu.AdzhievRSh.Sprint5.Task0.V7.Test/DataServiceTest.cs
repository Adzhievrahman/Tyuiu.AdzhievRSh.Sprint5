using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AdzhievRSh.Sprint5.Task0.V7.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task0.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void SaveToFileTextData_WritesResult()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(4);

            Assert.AreEqual("OutPutFileTask0.txt", Path.GetFileName(path));
            Assert.AreEqual("-6", File.ReadAllText(path));
        }
    }
}
