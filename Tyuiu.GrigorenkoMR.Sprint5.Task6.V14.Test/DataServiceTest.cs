using System.IO;
using Tyuiu.GrigorenkoMR.Sprint5.Task6.V14.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task6.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string tempPath = Path.GetTempFileName();
            File.WriteAllText(tempPath, "Привет, как дела? Хорошо! Спасибо.");
            int res = ds.LoadFromDataFile(tempPath);
            Assert.AreEqual(4, res);
            File.Delete(tempPath);
        }
    }
}