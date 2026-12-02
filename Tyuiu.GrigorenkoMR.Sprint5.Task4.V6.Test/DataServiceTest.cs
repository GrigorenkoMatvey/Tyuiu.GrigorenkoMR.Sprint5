using System.IO;
using Tyuiu.GrigorenkoMR.Sprint5.Task4.V6.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task4.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();
            File.WriteAllText(tempPath, "1");
            double res = ds.LoadFromDataFile(tempPath);
            Assert.AreEqual(4.051, res);
            File.Delete(tempPath);
        }
    }
}