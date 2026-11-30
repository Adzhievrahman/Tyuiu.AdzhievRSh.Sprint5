using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.AdzhievRSh.Sprint5.Task5.V13.Lib
{
    public class DataService : ISprint5Task5V13
    {
        public double LoadFromDataFile(string path)
        {
            string[] values = File.ReadAllText(path).Split(
                new[] { ' ', '\t', '\r', '\n', ';' },
                StringSplitOptions.RemoveEmptyEntries);

            double sum = 0;
            int count = 0;
            foreach (string value in values)
            {
                if (TryReadNumber(value, out double number))
                {
                    AddToAverage(number, ref sum, ref count);
                }
                else
                {
                    foreach (string part in value.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (TryReadNumber(part, out number))
                        {
                            AddToAverage(number, ref sum, ref count);
                        }
                    }
                }
            }

            return count == 0 ? 0 : Math.Round(sum / count, 3);
        }

        private static bool TryReadNumber(string value, out double number)
        {
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number)
                || double.TryParse(value, NumberStyles.Float, CultureInfo.GetCultureInfo("ru-RU"), out number);
        }

        private static void AddToAverage(double number, ref double sum, ref int count)
        {
            if (number >= -1.5 && number <= 1.5)
            {
                sum += number;
                count++;
            }
        }
    }
}
