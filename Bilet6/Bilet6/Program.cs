using System;
using Bilet6;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 6---");

Person p1 = new Person { Name = "Олена", Age = 20 };
Person p2 = new Person { Name = "Олена", Age = 20 };
Person p3 = new Person { Name = "Іван", Age = 25 };

//ToString() — повертає рядкове представлення об'єкта
Console.WriteLine($"ToString(): {p1.ToString()}");

//Equals() — порівнює об'єкти за вмістом (властивостями), а не за посиланням
Console.WriteLine($"p1.Equals(p2): {p1.Equals(p2)}"); // True
Console.WriteLine($"p1.Equals(p3): {p1.Equals(p3)}"); // False

//GetHashCode() — повертає числовий хеш-код об'єкта
Console.WriteLine($"p1.GetHashCode(): {p1.GetHashCode()}");
Console.WriteLine($"p2.GetHashCode(): {p2.GetHashCode()}"); // такий самий, як у p1
Console.WriteLine($"p3.GetHashCode(): {p3.GetHashCode()}");

//GetType() — повертає точний тип об'єкта під час виконання програми
Console.WriteLine($"GetType(): {p1.GetType()}");