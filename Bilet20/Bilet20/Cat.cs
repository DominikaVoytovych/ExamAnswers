using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet20;

public class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }

    public override void Speak()
    {
        Console.WriteLine($"{Name}: Мяу!");
    }
}
