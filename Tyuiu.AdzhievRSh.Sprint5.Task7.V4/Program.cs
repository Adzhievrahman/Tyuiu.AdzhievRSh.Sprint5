using System.Text;
using Tyuiu.AdzhievRSh.Sprint5.Task7.V4.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task7.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Спринт #5 | Аджиев Р.Ш. | ИИПб-26-1";
            string border = new string('*', 82);
            Console.WriteLine(border);
            Console.WriteLine("* " + "Спринт #5. Обработка файлов".PadRight(78) + " *");
            Console.WriteLine("* " + "Задание #7. Вариант #4".PadRight(78) + " *");
            Console.WriteLine("* " + "Выполнил: Аджиев Р.Ш. | ИИПб-26-1".PadRight(78) + " *");
            Console.WriteLine("* " + "Заменить русские буквы на # и записать итог в файл.".PadRight(78) + " *");
            Console.WriteLine(border);

            DataService ds = new DataService();
            const string fileName = "InPutDataFileTask7V4.txt";
            string path = args.Length > 0 ? args[0] : Path.Combine(@"C:\DataSprint5", fileName);
            if (args.Length == 0 && !File.Exists(path))
            {
                path = Path.Combine(AppContext.BaseDirectory, fileName);
            }

            string outputPath = ds.LoadDataAndSave(path);
            Console.WriteLine("Файл: " + outputPath);
            Console.WriteLine("Результат:");
            Console.WriteLine(File.ReadAllText(outputPath));
        }
    }
}
