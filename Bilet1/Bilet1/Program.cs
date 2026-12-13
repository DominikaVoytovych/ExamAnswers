using Bilet1;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Bilet 1---");

//Створюємо об'єкт моделі та передаємо у ViewModel
Person person = new Person { Name = "Олена", Age = 20 };
PersonViewModel vm = new PersonViewModel(person);

//Підписуємося на подію зміни властивості
vm.PropertyChanged += (sender, e) =>
{
    Console.WriteLine($"Змінено властивість: {e.PropertyName}");
};

//Змінюємо дані — у консоль виведуться повідомлення про зміни
vm.Name = "Іван";
vm.Age = 25;

Console.WriteLine($"Результат: {vm.Name}, {vm.Age} років");