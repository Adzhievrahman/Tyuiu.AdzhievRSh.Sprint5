using System.Text;
using Tyuiu.AdzhievRSh.Sprint5.Task2.V14.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task2.V14
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Спринт #5 | Аджиев Р.Ш. | ИИПб-26-1";
            string border = new string('*', 82);
            Console.WriteLine(border);
            Console.WriteLine("* " + "Спринт #5. Обработка файлов".PadRight(78) + " *");
            Console.WriteLine("* " + "Задание #2. Вариант #14".PadRight(78) + " *");
            Console.WriteLine("* " + "Выполнил: Аджиев Р.Ш. | ИИПб-26-1".PadRight(78) + " *");
            Console.WriteLine("* " + "Преобразовать матрицу 3×3 и сохранить её в CSV.".PadRight(78) + " *");
            Console.WriteLine(border);

            DataService ds = new DataService();
            int[,] matrix = new int[3, 3];
            Console.WriteLine("Введи девять целых чисел по одному.");

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Console.Write($"[{row + 1},{col + 1}] = ");
                    string? text = Console.ReadLine();
                    if (!int.TryParse(text, out matrix[row, col]))
                    {
                        Console.Error.WriteLine("Ожидалось целое число.");
                        Environment.ExitCode = 1;
                        return;
                    }
                }
            }

            string path = ds.SaveToFileTextData(matrix);
            Console.WriteLine("Результат:");
            Console.WriteLine(File.ReadAllText(path));
            Console.WriteLine("Файл: " + path);
        }
    }
}
