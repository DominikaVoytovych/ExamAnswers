using System;
using System.Collections.Generic;
using System.IO;
using Bilet5;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 5---");

FileReaderService fileReader = new FileReaderService();

//Спроба прочитати неіснуючий файл (спрацює блок catch)
List<string> emptyResult = fileReader.ReadLinesFromFile("missing.txt");
Console.WriteLine($"Кількість прочитаних рядків: {emptyResult.Count}\n");

//Створюємо тестовий файл та читаємо його вміст
string sampleFile = "data.txt";
File.WriteAllLines(sampleFile, new[] { "Перший рядок", "Другий рядок", "Третій рядок" });

List<string> lines = fileReader.ReadLinesFromFile(sampleFile);
Console.WriteLine("Прочитані рядки з файлу:");

foreach (string line in lines)
{
    Console.WriteLine($"- {line}");
}
Console.WriteLine("Hello, World!");
