using System;
using System.Collections.Generic;
using Bilet4;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 4---");

// Створюємо список базового типу Shape з об'єктами Circle та Square
List<Shape> shapes = new List<Shape>
{
    new Circle(5),
    new Square(4),
    new Circle(2.5)
};

// Викликаємо GetArea() для всіх елементів списку
foreach (Shape shape in shapes)
{
    Console.WriteLine($"{shape.GetType().Name}: площа = {shape.GetArea():F2}");
}