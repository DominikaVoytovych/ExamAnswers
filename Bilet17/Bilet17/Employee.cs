using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet17;

public abstract class Employee
{
    public string Name { get; set; }

    protected Employee(string name)
    {
        Name = name;
    }

    public abstract decimal CalculateSalary();
}
