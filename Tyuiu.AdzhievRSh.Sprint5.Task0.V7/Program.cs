using System.Text;
using Tyuiu.AdzhievRSh.Sprint5.Task0.V7.Lib;

namespace Tyuiu.AdzhievRSh.Sprint5.Task0.V7
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Спринт #5 | Аджиев Р.Ш. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5. Обработка файлов                                             *");
            Console.WriteLine("* Задание #0. Вариант #7                                                   *");
            Console.WriteLine("* Выполнил: Аджиев Р.Ш. | ИИПб-26-1                                        *");
            Console.WriteLine("* Условие: вычислить F(x) и записать результат в текстовый файл.           *");
            Console.WriteLine("***************************************************************************");

            int x = 4;
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(x);

            Console.WriteLine("x = " + x);
            Console.WriteLine("Файл: " + path);
            Console.WriteLine("Результат: " + File.ReadAllText(path));
        }
    }
}
