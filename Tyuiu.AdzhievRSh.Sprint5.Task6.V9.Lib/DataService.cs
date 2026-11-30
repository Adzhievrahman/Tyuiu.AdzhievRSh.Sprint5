using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.AdzhievRSh.Sprint5.Task6.V9.Lib
{
    public class DataService : ISprint5Task6V9
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            return Regex.Count(text, @"\b\p{L}{3}\b");
        }
    }
}
