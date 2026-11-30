using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AdzhievRSh.Sprint5.Task3.V6.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task3.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ProcessData_ReturnsExpectedResult()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(3);
            using BinaryReader reader = new BinaryReader(File.OpenRead(path));

            Assert.AreEqual(0.866, reader.ReadDouble(), 0.000001);
            Assert.AreEqual(sizeof(double), (int)reader.BaseStream.Length);
        }
    }
}
