using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet16;

public sealed class Car : Vehicle
{
    public int DoorsCount { get; set; }

    public override void Drive()
    {
        Console.WriteLine($"Автомобіль {Brand} ({DoorsCount} дв.) їде по дорозі.");
    }
}
