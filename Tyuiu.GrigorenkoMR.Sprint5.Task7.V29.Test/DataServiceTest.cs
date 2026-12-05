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
            File.WriteAllText(tempInputPath, "a1b 2 c34 d5 e6");
            string outputPath = ds.LoadDataAndSave(tempInputPath);
            string resultText = File.ReadAllText(outputPath);
            Assert.AreEqual("ab  c34 d e", resultText.Trim());
            File.Delete(tempInputPath);
            File.Delete(outputPath);
        }
    }
}