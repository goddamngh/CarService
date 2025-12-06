using CarService.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarService.Data.Interfaces
{
    public interface IRepairApplicationsRepository
    {
        List<RepairApplication> GetAll(RepairApplicationFilter filter);
        Guid Add(RepairApplication app);
        bool Update(RepairApplication app);
        bool Delete(RepairApplication app);
    }
}
