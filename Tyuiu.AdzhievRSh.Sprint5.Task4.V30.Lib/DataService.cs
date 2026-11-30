using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.AdzhievRSh.Sprint5.Task4.V30.Lib
{
    public class DataService : ISprint5Task4V30
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path).Trim();
            double x;
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out x))
            {
                x = double.Parse(text, NumberStyles.Float, CultureInfo.GetCultureInfo("ru-RU"));
            }

            double result = Math.Pow(x, 3) - Math.Tan(x) + 2.03 * x;
            return Math.Round(result, 3);
        }
    }
}
