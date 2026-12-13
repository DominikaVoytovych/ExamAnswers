using System;
using System.Collections.Generic;
using Bilet15;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 15---");

//Створюємо оригінальний об'єкт
Student original = new Student("Олена", 19, "21-КН", new List<int> { 10, 8, 11 });

//Створюємо повний дублікат через конструктор копіювання
Student copy = new Student(original);

//Змінюємо дані у копії — оригінал залишається без змін
copy.Name = "Іван";
copy.Grades.Add(12);

Console.WriteLine("Оригінал:");
original.PrintInfo();

Console.WriteLine("Копія після змін:");
copy.PrintInfo();