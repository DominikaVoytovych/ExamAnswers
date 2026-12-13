using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet10;

public class DivisionCalculator
{
    public void Divide(int dividend)
    {
        try
        {
            Console.Write($"Введіть число, на яке поділити {dividend}: ");
            int divisor = int.Parse(Console.ReadLine() ?? "");

            int result = dividend / divisor;
            Console.WriteLine($"Результат: {dividend} / {divisor} = {result}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Помилка: введено некоректне число");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Помилка: ділення на нуль неможливе");
        }
        finally
        {
            Console.WriteLine("Спроба виконана");
        }
    }
}
