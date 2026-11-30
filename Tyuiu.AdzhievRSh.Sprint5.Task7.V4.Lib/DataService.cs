using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.AdzhievRSh.Sprint5.Task7.V4.Lib
{
    public class DataService : ISprint5Task7V4
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);
            StringBuilder result = new StringBuilder(text.Length);

            foreach (char symbol in text)
            {
                bool isRussianLetter = symbol is >= 'А' and <= 'Я'
                    or >= 'а' and <= 'я'
                    or 'Ё' or 'ё';
                result.Append(isRussianLetter ? '#' : symbol);
            }

            string outputPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V4.txt");
            File.WriteAllText(outputPath, result.ToString());
            return outputPath;
        }
    }
}
