using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet8;

public class Cat : Animal
{
    public Cat(string name, int age) : base(name, age)
    {
    }

    public override void Speak()
    {
        Console.WriteLine($"{Name} ({Age} р.): Мяу!");
    }
}
