using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarService.Data.InMemory;
using CarService.Data.Interfaces;
using CarService.Domain.Statistics;

namespace CarService.Services
{
    /// <summary>
    /// Сервис для расчёта статистики по заявкам
    /// </summary>
    public class StatisticsService
    {
        private readonly IRepairApplicationsRepository _listRepairApplications;
        public StatisticsService(IRepairApplicationsRepository listRepairApplications)
        {
            _listRepairApplications = listRepairApplications;
        }
        public List<StatusStatisticItem> GetByRepairApplicationStatus(RepairApplicationFilter filter)
        {
            var items = _listRepairApplications.GetAll(filter);

            return items
                .GroupBy(x => x.StatusApplication)
                .Select(g => new StatusStatisticItem
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .OrderBy(s => s.Status)
                .ToList();
        }
        public List<AutoMechanicStatisticItem> GetRepairApplicationByAutoMechanic(RepairApplicationFilter filter)
        {
            var items = _listRepairApplications.GetAll(filter);
            return items
                .Where(r => r.AutoMechanic != null)
                .GroupBy(r => r.AutoMechanic!.ID)
                .Select(g => new AutoMechanicStatisticItem
                {
                    ID = g.Key,
                    Name = g.First().AutoMechanic.ToString(),
                    Count = g.Count()
                })
                .OrderByDescending(m => m.Count)
                .ToList();
        }
        public List<MonthStatisticItem> GetByMonth(RepairApplicationFilter filter)
        {
            var items = _listRepairApplications.GetAll(filter);
            return items
            .GroupBy(x => new { x.DateCreated.Year, x.DateCreated.Month })
            .Select(g => new MonthStatisticItem
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Count = g.Count()
            })
            .OrderBy(m => m.Year)
            .ThenBy(m => m.Month)
            .ToList();
        }

    }

}
