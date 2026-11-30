using System.Text;
using Tyuiu.AdzhievRSh.Sprint5.Task4.V30.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task4.V30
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
            Console.WriteLine("* " + "Задание #4. Вариант #30".PadRight(78) + " *");
            Console.WriteLine("* " + "Выполнил: Аджиев Р.Ш. | ИИПб-26-1".PadRight(78) + " *");
            Console.WriteLine("* " + "Прочитать x из файла и вычислить значение формулы.".PadRight(78) + " *");
            Console.WriteLine(border);

            DataService ds = new DataService();
            string path = args.Length > 0
                ? args[0]
                : Path.Combine(@"C:\DataSprint5", "InPutDataFileTask4V0.txt");

            if (args.Length == 0 && !File.Exists(path))
            {
                path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask4V30.txt");
            }

            if (!File.Exists(path))
            {
                Console.Write("Путь к входному файлу: ");
                path = Console.ReadLine() ?? string.Empty;
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine("Входной файл не найден.");
                    Environment.ExitCode = 1;
                    return;
                }
            }

            Console.WriteLine("Результат: " + ds.LoadFromDataFile(path));
        }
    }
}
