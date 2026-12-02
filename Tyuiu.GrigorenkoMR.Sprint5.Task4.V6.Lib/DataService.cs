using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task4.V6.Lib
{
    public class DataService : ISprint5Task4V6
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();
            double x = Convert.ToDouble(strX.Replace('.', ','));
            double res = Math.Round(1.0 / Math.Cos(x) + 2.2 * Math.Pow(x, 2), 3);
            return res;
        }
    }
}