using System.Text;
using Tyuiu.AdzhievRSh.Sprint5.Task5.V13.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task5.V13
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
            Console.WriteLine("* " + "Задание #5. Вариант #13".PadRight(78) + " *");
            Console.WriteLine("* " + "Выполнил: Аджиев Р.Ш. | ИИПб-26-1".PadRight(78) + " *");
            Console.WriteLine("* " + "Найти среднее чисел из диапазона от −1,5 до 1,5.".PadRight(78) + " *");
            Console.WriteLine(border);

            DataService ds = new DataService();
            string path = args.Length > 0
                ? args[0]
                : Path.Combine(@"C:\DataSprint5", "InPutDataFileTask5V13.txt");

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
