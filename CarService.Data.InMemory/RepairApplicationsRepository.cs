using CarService.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using CarService.Domain;

namespace CarService.Data.InMemory
{
    public class RepairApplicationsRepository : IRepairApplicationsRepository
    {
        private readonly List<RepairApplication> _listRepairApplications = new();

        public List<RepairApplication> GetAll(RepairApplicationFilter filter)
        {
            var result = _listRepairApplications.AsEnumerable();

            if (filter.StartDate.HasValue)
                result = result.Where(r => r.DateCreated >= filter.StartDate.Value);
            if (filter.EndDate.HasValue)
                result = result.Where(r => r.DateCreated <= filter.EndDate.Value);
            if (filter.AutoMechanic.HasValue)
                result = result.Where(r => r.AutoMechanic.ID == filter.AutoMechanic.Value);
            return result.ToList();

        }
        public Guid Add(RepairApplication repairApplication)
        {
            ArgumentNullException.ThrowIfNull(repairApplication);

            _listRepairApplications.Add(repairApplication);
            return repairApplication.ID;
        }
        public bool Delete(RepairApplication repairApplication)
        {
            ArgumentNullException.ThrowIfNull(repairApplication);

            _listRepairApplications.Remove(repairApplication);

            return true;
        }
        public bool Update(RepairApplication repairApplication)
        {
            ArgumentNullException.ThrowIfNull(repairApplication);

            var index = _listRepairApplications.FindIndex(a => a.ID == repairApplication.ID);

            if (index == -1)
            {
                throw new KeyNotFoundException($"Application with ID {repairApplication.ID} not found");
            }

            _listRepairApplications[index] = repairApplication;
            return true;
        }
    }
}
