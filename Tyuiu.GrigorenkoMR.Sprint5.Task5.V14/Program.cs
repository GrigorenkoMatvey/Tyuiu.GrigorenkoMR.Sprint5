using System.IO;
using Tyuiu.GrigorenkoMR.Sprint5.Task5.V14.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task5.V14
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Григоренко М. Р. | ИСПб - 26 - 1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение данных из файла и обработка чисел                          *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #14                                                             *");
            Console.WriteLine("* Выполнил: Григоренко Матвей Романович | ИСПб - 26 - 1                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask5V14.txt. Найти факториал    *");
            Console.WriteLine("* наибольшего целого числа, которое делится на 3, в файле.                *");
            Console.WriteLine("* Полученный результат вывести на консоль.                                *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine("C:\\", "DataSprint5", "InPutDataFileTask5V14.txt");
            Console.WriteLine("Данные находятся в файле: " + path);

            if (!File.Exists(path))
            {
                Console.WriteLine("\nОШИБКА: Файл не найден!");
                Console.WriteLine("Создайте папку C:\\DataSprint5\\ и скопируйте туда файл InPutDataFileTask5V14.txt");
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double res = ds.LoadFromDataFile(path);
            Console.WriteLine("Факториал наибольшего целого числа, делящегося на 3 = " + res);

            Console.ReadKey();
        }
    }
}