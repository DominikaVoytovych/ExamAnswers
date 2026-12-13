using System;
using System.Collections.Generic;
using Bilet20;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 20---");

// Поліморфна колекція - містить різні типи спадкоємців під єдиним базовим типом Animal
List<Animal> animals = new List<Animal>
{
    new Dog("Бобік"),
    new Cat("Пєтька"),
    new Dog("Гавка")
};

foreach (Animal animal in animals)
{
    animal.Speak();
}