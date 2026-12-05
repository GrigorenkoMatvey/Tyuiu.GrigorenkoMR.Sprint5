using System.IO;
using Tyuiu.GrigorenkoMR.Sprint5.Task7.V29.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task7.V29
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Григоренко М. Р. | ИСПб - 26 - 1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #29                                                             *");
            Console.WriteLine("* Выполнил: Григоренко Матвей Романович | ИСПб - 26 - 1                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask7V29.txt. Удалить все          *");
            Console.WriteLine("* однозначные числа из файла. Результат сохранить в выходной файл.        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine("C:\\", "DataSprint5", "InPutDataFileTask7V29.txt");
            Console.WriteLine("Исходный файл: " + path);

            if (!File.Exists(path))
            {
                Console.WriteLine("\nОШИБКА: Файл не найден! Создайте папку C:\\DataSprint5\\ и положите туда файл.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.LoadDataAndSave(path);

            Console.WriteLine("Файл сохранен по пути: " + res);

            Console.WriteLine("\nСодержимое обработанного файла:");
            Console.WriteLine(File.ReadAllText(res));

            Console.ReadKey();
        }
    }
}