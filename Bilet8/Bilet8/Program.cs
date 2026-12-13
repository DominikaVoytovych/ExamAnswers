using System;
using System.Collections.Generic;
using Bilet8;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 8---");

//Поліморфізм - посилання базового типу Animal вказують на об'єкти Dog та Cat
List<Animal> animals = new List<Animal>
{
    new Dog("Бобік", 3),
    new Cat("Семен", 2),
    new Dog("міні-піг", 5)
};

foreach (Animal animal in animals)
{
    animal.Speak();
}
Console.WriteLine("Hello, World!");
