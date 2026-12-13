using System;
using Bilet7;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 7---");

//Тестування з типом int
Box<int> intBox = new Box<int>(42);
Console.WriteLine($"Box<int>: {intBox.Value}");

//Тестування з типом string
Box<string> stringBox = new Box<string>("Гарного настрою");
Console.WriteLine($"Box<string>: {stringBox.Value}");

//Тестування з типом DateTime
Box<DateTime> dateBox = new Box<DateTime>(DateTime.Now);
Console.WriteLine($"Box<DateTime>: {dateBox.Value:dd.MM.yyyy HH:mm}");