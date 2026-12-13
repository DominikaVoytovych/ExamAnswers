using System;
using MathLibrary;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 13---");

Calculator calculator = new Calculator();

double sum = calculator.Add(12, 8);
double product = calculator.Multiply(12, 8);

Console.WriteLine($"Додавання: 12 + 8 = {sum}");
Console.WriteLine($"Множення: 12 * 8 = {product}");