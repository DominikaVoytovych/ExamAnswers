using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet8;

public class Dog : Animal
{
    public Dog(string name, int age) : base(name, age)
    {
    }

    public override void Speak()
    {
        Console.WriteLine($"{Name} ({Age} р.): Гав-гав!");
    }
}
