using System.IO;
using Tyuiu.GrigorenkoMR.Sprint5.Task3.V1.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task3.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            int x = 3;
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");

            DataService ds = new DataService();
            string resPath = ds.SaveToFileTextData(x);

            // 1. Проверяем путь
            Assert.AreEqual(path, resPath);

            // 2. Проверяем существование файла
            FileInfo fileInfo = new FileInfo(resPath);
            Assert.IsTrue(fileInfo.Exists, "Бинарный файл не был создан!");

            // 3. Проверяем значение внутри файла
            using (BinaryReader reader = new BinaryReader(File.Open(resPath, FileMode.Open)))
            {
                double actualValue = reader.ReadDouble();
                double expectedValue = 1.056; 

                Assert.AreEqual(expectedValue, actualValue, "Значение в файле не совпадает с ожидаемым.");
            }
        }
    }
}