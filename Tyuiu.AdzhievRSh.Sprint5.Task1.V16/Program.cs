using System.Text;
using Tyuiu.AdzhievRSh.Sprint5.Task1.V16.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task1.V16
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
            Console.WriteLine("* " + "Задание #1. Вариант #16".PadRight(78) + " *");
            Console.WriteLine("* " + "Выполнил: Аджиев Р.Ш. | ИИПб-26-1".PadRight(78) + " *");
            Console.WriteLine("* " + "Табулировать функцию и записать значения в файл.".PadRight(78) + " *");
            Console.WriteLine(border);

            DataService ds = new DataService();
            const int start = -5;
            const int end = 5;
            string path = ds.SaveToFileTextData(start, end);
            Console.WriteLine("x  | F(x)");
            string[] lines = File.ReadAllLines(path);

            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine($"{start + i,2} | {lines[i]}");
            }

            Console.WriteLine("Файл: " + path);
        }
    }
}
