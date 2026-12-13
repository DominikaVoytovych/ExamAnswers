using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet17;

public class FixedSalaryEmployee : Employee
{
    public decimal MonthlySalary { get; set; }

    public FixedSalaryEmployee(string name, decimal monthlySalary) : base(name)
    {
        MonthlySalary = monthlySalary;
    }

    public override decimal CalculateSalary()
    {
        return MonthlySalary;
    }
}
