using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.AdzhievRSh.Sprint5.Task3.V6.Lib
{
    public class DataService : ISprint5Task3V6
    {
        public string SaveToFileTextData(int x)
        {
            double denominator = Math.Sqrt((double)x * x + x);
            double result = denominator == 0 ? 0 : x / denominator;
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");

            using (BinaryWriter writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write(Math.Round(result, 3));
            }

            return path;
        }
    }
}
