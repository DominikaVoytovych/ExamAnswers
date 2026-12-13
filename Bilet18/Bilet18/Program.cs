using System;
using Bilet18;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 18---");

TypeConverter converter = new TypeConverter();

//Успішне приведення (значення має тип int)
try
{
    object validValue = 42;
    int number = converter.ConvertToInt(validValue);
    Console.WriteLine($"Успішно приведено: {number}");
}
catch (InvalidTypeException ex)
{
    Console.WriteLine($"Помилка: {ex.Message}");
}

//Невдале приведення (значення має тип string -> спрацює InvalidTypeException)
try
{
    object invalidValue = "Текст";
    int number = converter.ConvertToInt(invalidValue);
    Console.WriteLine($"Успішно приведено: {number}");
}
catch (InvalidTypeException ex)
{
    Console.WriteLine($"Перехоплено власний виняток: {ex.Message}");
}