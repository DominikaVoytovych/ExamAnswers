using System;
using Bilet16;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 16---");

Car car = new Car { Brand = "Toyota", DoorsCount = 4 };
car.Drive();