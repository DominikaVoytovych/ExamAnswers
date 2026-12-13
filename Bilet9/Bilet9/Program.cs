using System;
using Bilet9;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 9---");

// Створюємо об'єкт єдиного класу User
User user = new User
{
    Name = "Олена",
    Email = "olena@example.com",
    Age = 20
};

// Викликаємо методи, описані у User.Methods.cs
user.PrintInfo();
Console.WriteLine($"Повнолітній користувач: {user.IsAdult()}");