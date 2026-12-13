using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet5;

public class FileReaderService
{
    public List<string> ReadLinesFromFile(string filePath)
    {
        try
        {
            string[] lines = File.ReadAllLines(filePath);
            return new List<string>(lines);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Помилка: файл '{filePath}' не знайдено.");
            return new List<string>();
        }
    }
}
