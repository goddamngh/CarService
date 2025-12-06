using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarService.Domain
{
    public class RepairApplication
    {
        public Guid ID { get; set; }
        public string ClientFirstName { get; set; }
        public string ClientLastName { get; set; }
        public string ClientPatronymic { get; set; }
        public string DescriptionOfTheProblem { get; set; }
        public string CarModel {  get; set; }
        public RepairApplicationStatus StatusApplication { get; set; }
        public AutoMechanic AutoMechanic { get; set; }
        public DateTime DateCreated { get; set; }

        public RepairApplication()
        {
            ClientFirstName = "Имя";
            ClientLastName = "Фамилия";
            ClientPatronymic = "Отчество";
            DescriptionOfTheProblem = "Описание проблемы";
            CarModel = "Модель машины";
            ID = Guid.NewGuid();
            StatusApplication = RepairApplicationStatus.New;
            AutoMechanic = AutoMechanic.ListAutoMechanics[0];
            DateCreated = DateTime.Now;
        }

        public RepairApplication( string str = "RandomRepairApplication")
        {
            ClientFirstName = "Имя";
            ClientLastName = "Фамилия";
            ClientPatronymic = "Отчество";
            DescriptionOfTheProblem = "Описание проблемы";
            CarModel = "Модель машины";
            ID = Guid.NewGuid();


            var statuses = Enum.GetValues(typeof(RepairApplicationStatus));
            StatusApplication = (RepairApplicationStatus)statuses.GetValue(Random.Shared.Next(statuses.Length));

            
            int randomIndex = Random.Shared.Next(AutoMechanic.ListAutoMechanics.Count);
            AutoMechanic = AutoMechanic.ListAutoMechanics[randomIndex];

            int daysBack = Random.Shared.Next(0, 60);
            DateCreated = DateTime.Now.AddDays(-daysBack).Date;
        }

        public RepairApplication(Guid repairApplicationID, string clientFirstName, string clientLastName, 
            string clientPatronymic, string descriptionOfTheProblem, string carModel,
            RepairApplicationStatus statusApplication,
            AutoMechanic autoMechanic, DateTime dateCreated)
        {
            ClientFirstName = clientFirstName;
            ClientLastName = clientLastName;
            ClientPatronymic = clientPatronymic;
            DescriptionOfTheProblem = descriptionOfTheProblem;
            CarModel = carModel;
            StatusApplication = statusApplication;
            ID = repairApplicationID;
            AutoMechanic = autoMechanic;
            DateCreated = dateCreated;
        }

        public void CopyFrom(RepairApplication other)
        {
            ClientFirstName = other.ClientFirstName;
            ClientLastName = other.ClientLastName;
            ClientPatronymic = other.ClientPatronymic;
            DescriptionOfTheProblem = other.DescriptionOfTheProblem;
            CarModel = other.CarModel;
            StatusApplication = other.StatusApplication;
            AutoMechanic = other.AutoMechanic;
            DateCreated = other.DateCreated;
        }
    }
}
