using System;
using Bilet3;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 3---");

//Створення рахунку з коректним балансом
BankAccount account = new BankAccount(1000);
Console.WriteLine($"Початковий баланс: {account.Balance} грн");

//Коректне оновлення балансу
account.Balance = 2500;
Console.WriteLine($"Оновлений баланс: {account.Balance} грн");

//Спроба встановити некоректне значення
try
{
    account.Balance = -500;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Помилка валідації: {ex.Message}");
}