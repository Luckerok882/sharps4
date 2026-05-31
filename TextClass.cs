using System;
using System.IO;

namespace KontolnaRObota
{
    public delegate string TextOperation(string input);

    internal class TextClass
    {
        private const string filePath = "C:\\Users\\Aleks1G\\OneDrive\\Рабочий стол\\СS_university\\CS_lab_3_semester\\KontolnaRObota\\textPD21.txt";
        private const string resultPath = "C:\\Users\\Aleks1G\\OneDrive\\Рабочий стол\\СS_university\\CS_lab_3_semester\\KontolnaRObota\\resultPD2X.txt";

        public static string FileToUpperCase(string input)
        {
            return input.ToUpper();
        }

        public static string CharCount(string input)
        {
            return $"Кількість символів: {input.Length}";
        }

        public static string WordsCount(string input)
        {
            var words = input.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            return $"Кількість слів: {words.Length}";
        }

        public static void ProcessFile(TextOperation operation)
        {
            string[] lines = File.ReadAllLines(filePath);

            using (StreamWriter writer = new StreamWriter(resultPath, true))
            {
                
                foreach (var line in lines)
                {
                    string result = operation(line);
                    writer.WriteLine(result);
                }
                writer.WriteLine("-----");
            }
        }
    }
}