using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.AdzhievRSh.Sprint5.Task2.V14.Lib
{
    public class DataService : ISprint5Task2V14
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");
            string[] rows = new string[matrix.GetLength(0)];

            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                string[] values = new string[matrix.GetLength(1)];
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    values[col] = matrix[row, col] > 0 ? "1" : "0";
                }

                rows[row] = string.Join(";", values);
            }

            File.WriteAllLines(path, rows);
            return path;
        }
    }
}
