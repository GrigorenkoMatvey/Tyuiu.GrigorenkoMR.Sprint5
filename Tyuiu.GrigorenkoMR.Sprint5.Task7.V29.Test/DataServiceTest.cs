using System.IO;
using Tyuiu.GrigorenkoMR.Sprint5.Task7.V29.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task7.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadDataAndSave()
        {
            DataService ds = new DataService();
            string tempInputPath = Path.GetTempFileName();
            File.WriteAllText(tempInputPath, "сегодня 12 завтра 4 послезавтра 34 и потом 4 5 6 ");
            string outputPath = ds.LoadDataAndSave(tempInputPath);
            string resultText = File.ReadAllText(outputPath);
            Assert.AreEqual("сегодня 12 завтра  послезавтра 34 и потом", resultText.Trim());
            File.Delete(tempInputPath);
            File.Delete(outputPath);
        }
    }
}