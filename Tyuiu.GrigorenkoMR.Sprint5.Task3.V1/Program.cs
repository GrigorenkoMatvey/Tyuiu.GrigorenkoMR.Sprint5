using System.IO;
using Tyuiu.GrigorenkoMR.Sprint5.Task3.V1.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task3.V1
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 3;
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Григоренко М. Р. | ИСПб - 26 - 1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Файловые операции (бинарные файлы)                                *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #1                                                              *");
            Console.WriteLine("* Выполнил: Григоренко Матвей Романович | ИСПб - 26 - 1                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение y(x) = (x^3 - 8) / (2x^2) вычислить его значение при x=3,*");
            Console.WriteLine("* результат сохранить в бинарный файл OutPutFileTask3.bin и вывести на    *");
            Console.WriteLine("* консоль. Округлить до трёх знаков после запятой.                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("x = " + x);

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string resPath = ds.SaveToFileTextData(x);
            Console.WriteLine("Файл: " + resPath);
            Console.WriteLine("Создан!");

            using (BinaryReader reader = new BinaryReader(File.Open(resPath, FileMode.Open)))
            {
                double result = reader.ReadDouble();
                Console.WriteLine("Значение y(x) = " + result);
            }
            Console.ReadKey();
        }
    }
}