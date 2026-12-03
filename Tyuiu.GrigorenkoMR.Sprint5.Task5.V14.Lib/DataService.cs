using System.IO;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task5.V14.Lib
{
    public class DataService : ISprint5Task5V14
    {
        public double LoadFromDataFile(string path)
        {
            double maxInt = 0;
            bool found = false;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(new char[] { ' ', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string part in parts)
                    {
                        string normalizedPart = part.Replace(',', '.');

                        if (double.TryParse(normalizedPart, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                        {
                            if (val == Math.Floor(val))
                            {
                                int intVal = (int)val;
                                if (intVal % 3 == 0 && intVal > 0)
                                {
                                    if (!found || intVal > maxInt)
                                    {
                                        maxInt = intVal;
                                        found = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (!found) return 0;

            double factorial = 1;
            for (int i = 1; i <= maxInt; i++)
            {
                factorial *= i;
            }

            return factorial;
        }
    }
}