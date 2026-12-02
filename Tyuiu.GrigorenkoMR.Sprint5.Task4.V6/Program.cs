using System;
using System.IO;
using Tyuiu.GrigorenkoMR.Sprint5.Task4.V6.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task4.V6
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Григоренко М. Р. | ИСПб - 26 - 1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение данных из файла                                            *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #6                                                              *");
            Console.WriteLine("* Выполнил: Григоренко Матвей Романович | ИСПб - 26 - 1                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask4V6.txt (файл взять из архива).*");
            Console.WriteLine("* Прочитать значение из файла и подставить вместо Х в формулу:            *");
            Console.WriteLine("* y = 1/cos(x) + 2.2x^2. Округлить до трёх знаков и вывести на консоль.   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine("C:\\", "DataSprint5", "InPutDataFileTask4V6.txt");

            if (!File.Exists(path))
            {
                Console.WriteLine($"ОШИБКА: Файл по пути {path} не найден!");
                Console.WriteLine("Убедитесь, что вы создали папку C:\\DataSprint5\\ и скопировали туда файл.");
                Console.ReadKey();
                return;
            }


            string text = File.ReadAllText(path);
            double x = Convert.ToDouble(text.Replace('.', ','));

            Console.WriteLine($"Прочитанное значение x = {x}");

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double res = ds.LoadFromDataFile(path);

            Console.WriteLine("Значение y(x) = " + res);

            Console.ReadKey();
        }
    }
}