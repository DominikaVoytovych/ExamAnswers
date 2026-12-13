using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet15;

public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Group { get; set; }
    public List<int> Grades { get; set; }

    // Звичайний конструктор
    public Student(string name, int age, string group, List<int> grades)
    {
        Name = name;
        Age = age;
        Group = group;
        Grades = new List<int>(grades);
    }

    // Конструктор копіювання
    public Student(Student other)
    {
        if (other == null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        Name = other.Name;
        Age = other.Age;
        Group = other.Group;
        // Створюємо новий список, щоб копія була повністю незалежною від оригіналу
        Grades = new List<int>(other.Grades);
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Студент: {Name}, вік: {Age}, група: {Group}, оцінки: [{string.Join(", ", Grades)}]");
    }
}
