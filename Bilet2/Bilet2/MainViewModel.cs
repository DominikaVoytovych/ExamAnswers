using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace Bilet2
{
    public class MainViewModel
    {
        public ObservableCollection<Person> People { get; set; }

        public string NewName { get; set; } = "Новий користувач";
        public int NewAge { get; set; } = 20;

        public ICommand AddCommand { get; }

        public MainViewModel()
        {
            // Початкові дані для прикладу
            People = new ObservableCollection<Person>
            {
                new Person { Name = "Олена", Age = 21 },
                new Person { Name = "Іван", Age = 24 }
            };

            AddCommand = new RelayCommand(AddPerson);
        }

        private void AddPerson()
        {
            People.Add(new Person
            {
                Name = NewName,
                Age = NewAge
            });
        }
    }
}
