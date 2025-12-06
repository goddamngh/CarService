using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarService.Domain
{
    public class AutoMechanic
    {
        public Guid ID { get; set; }
        public string? AutoMechanicFirstName { get; set; }
        public string? AutoMechanicLastName { get; set; }
        public string? AutoMechanicPatronymic { get; set; }
        public int? AutoMechanicNumberPhone { get; set; }
        public static List<AutoMechanic> ListAutoMechanics = new List<AutoMechanic>
        {
            new AutoMechanic("Василий", "Свагов", "Александрович", 0),
            new AutoMechanic("Олег", "Ослепительный", "Прокофьевич", 1),
            new AutoMechanic("Андрей", "Лысый", "Денисович", 2)
        };
        protected AutoMechanic()
        {
        }
        public AutoMechanic(string firstName, string lastName,
            string patronymic, int numberOfPhone)
        {
            ID = Guid.NewGuid();
            AutoMechanicFirstName = firstName;
            AutoMechanicLastName = lastName;
            AutoMechanicPatronymic = patronymic;
            AutoMechanicNumberPhone = numberOfPhone;
        }
        public AutoMechanic(string str = "AllMechanics")
        {
            ID = Guid.Empty;
            AutoMechanicFirstName = "Все ";
            AutoMechanicLastName = "механики";
        }
        public override string ToString()
        {
            return $"{AutoMechanicFirstName} {AutoMechanicLastName}";
        }
    }
}
