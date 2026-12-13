using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet20;

public class Animal
{
    public string Name { get; set; }

    public Animal(string name)
    {
        Name = name;
    }

    public virtual void Speak()
    {
        Console.WriteLine($"{Name} видає звук.");
    }
}
