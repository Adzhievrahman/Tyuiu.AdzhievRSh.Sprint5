using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.AdzhievRSh.Sprint5.Task1.V16.Lib
{
    public class DataService : ISprint5Task1V16
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");
            List<string> lines = new List<string>();

            for (long x = startValue; x <= stopValue; x++)
            {
                double result = Math.Sin(x) + 2.0 * x / 3 - Math.Cos(x) * 4 * x;
                if (!double.IsFinite(result))
                {
                    result = 0;
                }

                lines.Add(Math.Round(result, 2).ToString("F2", CultureInfo.GetCultureInfo("ru-RU")));
            }

            File.WriteAllLines(path, lines);
            return path;
        }
    }
}
