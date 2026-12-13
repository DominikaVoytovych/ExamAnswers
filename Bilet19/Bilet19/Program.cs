using System;
using Bilet19;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 19---");

// Створюємо кілька об'єктів класу Session
Session s1 = new Session("Олена");
Session s2 = new Session("Іван");
Session s3 = new Session("Максим");

// Виводимо загальну кількість створених сесій
Console.WriteLine($"Загальна кількість сесій: {Session.Count}");