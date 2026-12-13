using System;
using Bilet11;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 11---");

//Копіювання структури (Value Type)
PointStruct s1 = new PointStruct(10, 20);
PointStruct s2 = s1; // Створюється повна незалежна копія даних
s2.X = 99;

Console.WriteLine("Структура (PointStruct):");
Console.WriteLine($"s1: X = {s1.X}, Y = {s1.Y}"); // Залишилось 10, 20
Console.WriteLine($"s2: X = {s2.X}, Y = {s2.Y}"); // Стало 99, 20

Console.WriteLine();

//Копіювання класу (Reference Type)
PointClass c1 = new PointClass(10, 20);
PointClass c2 = c1; // Копіюється лише посилання на той самий об'єкт у пам'яті
c2.X = 99;

Console.WriteLine("Клас (PointClass):");
Console.WriteLine($"c1: X = {c1.X}, Y = {c1.Y}"); // Змінилось на 99, 20!
Console.WriteLine($"c2: X = {c2.X}, Y = {c2.Y}"); // Стало 99, 20