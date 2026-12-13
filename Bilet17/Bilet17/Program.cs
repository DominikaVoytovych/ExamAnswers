using System;
using System.Collections.Generic;
using Bilet17;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 17---");

// Створюємо список співробітників різних типів
List<Employee> employees = new List<Employee>
{
    new HourlyEmployee("Олена Коваленко", 250m, 160),
    new FixedSalaryEmployee("Іван Петренко", 35000m),
    new HourlyEmployee("Максим Сидоренко", 300m, 120)
};

// Виводимо зарплату кожного співробітника
foreach (Employee employee in employees)
{
    Console.WriteLine($"Співробітник: {employee.Name} — Зарплата: {employee.CalculateSalary()} грн");
}