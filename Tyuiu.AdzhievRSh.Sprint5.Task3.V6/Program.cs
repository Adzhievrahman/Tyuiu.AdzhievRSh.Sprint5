using System.Text;
using Tyuiu.AdzhievRSh.Sprint5.Task3.V6.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task3.V6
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
            Console.WriteLine("* " + "Задание #3. Вариант #6".PadRight(78) + " *");
            Console.WriteLine("* " + "Выполнил: Аджиев Р.Ш. | ИИПб-26-1".PadRight(78) + " *");
            Console.WriteLine("* " + "Вычислить выражение и сохранить double в бинарный файл.".PadRight(78) + " *");
            Console.WriteLine(border);

            DataService ds = new DataService();
            int x = 3;
            string path = ds.SaveToFileTextData(x);
            using BinaryReader reader = new BinaryReader(File.OpenRead(path));
            Console.WriteLine("x = " + x);
            Console.WriteLine("Результат: " + reader.ReadDouble());
            Console.WriteLine("Файл: " + path);
        }
    }
}
