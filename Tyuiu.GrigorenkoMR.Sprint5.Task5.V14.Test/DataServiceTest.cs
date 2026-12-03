using System.IO;
using Tyuiu.GrigorenkoMR.Sprint5.Task5.V14.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task5.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadFromDataFile()
        {
            DataService ds = new DataService();
            string tempPath = Path.GetTempFileName();
            File.WriteAllLines(tempPath, new string[] { "9", "2.5", "12", "5", "6" });
            double res = ds.LoadFromDataFile(tempPath);
            Assert.AreEqual(479001600.00, res);
            File.Delete(tempPath);
        }
    }
}