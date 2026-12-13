using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet16;

public class Vehicle
{
    public string Brand { get; set; } = "";

    public virtual void Drive()
    {
        Console.WriteLine($"Транспортний засіб {Brand} рухається.");
    }
}
