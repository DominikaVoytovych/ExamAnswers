using System;
using Bilet14;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 14---");

Console.WriteLine($"До створення об'єктів: Count = {Counter.Count}");

// Створюємо 5 екземплярів класу Counter
for (int i = 1; i <= 5; i++)
{
    Counter item = new Counter();
    Console.WriteLine($"Створено об'єкт {i} -> Загальна кількість: {Counter.Count}");
}

Console.WriteLine($"Підсумок: створено {Counter.Count} екземплярів");