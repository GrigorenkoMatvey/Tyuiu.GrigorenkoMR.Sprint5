using System;
using System.IO;
using System.Text.RegularExpressions; 
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GrigorenkoMR.Sprint5.Task7.V29.Lib
{
    public class DataService : ISprint5Task7V29
    {
        public string LoadDataAndSave(string path)
        {
            string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V29.txt");

            FileInfo fileInfo = new FileInfo(pathSaveFile);
            if (fileInfo.Exists)
            {
                File.Delete(pathSaveFile);
            }

            string strLine = "";

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string processedLine = ""; 
                    for (int i = 0; i < line.Length; i++)
                    {
                        bool isSingleDigit = false;

                        if (char.IsDigit(line[i]))
                        {
                            bool leftIsDigit = (i > 0) && char.IsDigit(line[i - 1]);
                            bool rightIsDigit = (i < line.Length - 1) && char.IsDigit(line[i + 1]);

                            if (!leftIsDigit && !rightIsDigit)
                            {
                                isSingleDigit = true;
                            }
                        }

                        if (!isSingleDigit)
                        {
                            processedLine += line[i];
                        }
                    }
                    processedLine = Regex.Replace(processedLine, @"\s+", " ");
                    strLine += processedLine.Trim() + Environment.NewLine;
                }
            }
            File.WriteAllText(pathSaveFile, strLine.TrimEnd());

            return pathSaveFile;
        }
    }
}