using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet8;

public class Animal
{
    public string Name;
    public int Age;

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void Speak()
    {
        Console.WriteLine($"{Name} видає звук.");
    }
}
