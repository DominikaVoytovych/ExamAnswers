using System;

namespace Bilet9;

public partial class User
{
    public void PrintInfo()
    {
        Console.WriteLine($"Користувач: {Name}, Email: {Email}, Вік: {Age}");
    }

    public bool IsAdult()
    {
        return Age >= 18;
    }
}