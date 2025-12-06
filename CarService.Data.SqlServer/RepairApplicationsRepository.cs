using CarService.Data.Interfaces;
using CarService.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarService.Data.SqlServer
{
    public class RepairApplicationsRepository : IRepairApplicationsRepository
    {
        private readonly CarServiceDbContext _context;
        public RepairApplicationsRepository(CarServiceDbContext context)
        {
            _context = context;
        }
        public Guid Add(RepairApplication repairApplication)
        {
            _context.RepairApplications.Add(repairApplication);
            _context.SaveChanges();
            return repairApplication.ID;
        }
        public RepairApplication? GetById(int id)
        {
            return _context.RepairApplications.Find(id);
        }
        public List<RepairApplication> GetAll(RepairApplicationFilter filter)
        {
            var result = _context.RepairApplications.AsQueryable();

            if (filter.StartDate.HasValue)
                result = result.Where(r => r.DateCreated >= filter.StartDate.Value);
            if (filter.EndDate.HasValue)
                result = result.Where(r => r.DateCreated <= filter.EndDate.Value);
            if (filter.AutoMechanic.HasValue)
                result = result.Where(r => r.AutoMechanic.ID == filter.AutoMechanic.Value);

            return result.ToList();
        }
        public bool Update(RepairApplication repairApplication)
        {
            var existing = _context.RepairApplications.Find(repairApplication.ID);
            if (existing == null)
                return false;



            existing.CopyFrom(repairApplication);
            _context.SaveChanges();
            return true;
        }
        public bool Delete(RepairApplication repairApplication)
        {
            try
            {
                // Находим запись с отслеживанием
                var repairApp = _context.RepairApplications
                    .Include(r => r.AutoMechanic) // Включаем owned type
                    .FirstOrDefault(r => r.ID == repairApplication.ID);

                if (repairApp == null)
                    return false;

                // Отсоединяем AutoMechanic перед удалением
                _context.Entry(repairApp.AutoMechanic).State = EntityState.Detached;

                // Удаляем запись
                _context.RepairApplications.Remove(repairApp);

                // Сохраняем изменения
                int affected = _context.SaveChanges();
                return affected > 0;
            }
            catch (Exception ex)
            {
                // Для отладки
                System.Diagnostics.Debug.WriteLine($"Ошибка при удалении: {ex.Message}");
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
                return false;
            }
        }
    }
}
