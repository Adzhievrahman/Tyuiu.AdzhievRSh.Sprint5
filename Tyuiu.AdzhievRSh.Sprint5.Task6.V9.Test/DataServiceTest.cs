using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AdzhievRSh.Sprint5.Task6.V9.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task6.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow("Кот, пёс! море\nлес a123 и", 3)]
        [DataRow("четыре длинных слова", 0)]
        [DataRow("", 0)]
        public void LoadFromDataFile_CountsWordsOfThreeLetters(string text, int expected)
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, text);
                DataService ds = new DataService();
                Assert.AreEqual(expected, ds.LoadFromDataFile(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
