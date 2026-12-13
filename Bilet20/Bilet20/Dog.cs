using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet20;

public sealed class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public override void Speak()
    {
        Console.WriteLine($"{Name}: Гав-гав!");
    }
}
