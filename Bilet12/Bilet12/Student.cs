using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet12;

public class Student : Person
{
    public string Group { get; set; }

    public Student(string name, int age, string group) : base(name, age)
    {
        Group = group;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Студент: {Name}, вік: {Age}, група: {Group}");
    }
}
