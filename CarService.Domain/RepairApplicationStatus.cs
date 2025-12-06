using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarService.Domain
{
    public enum RepairApplicationStatus
    {
        New,
        Pending,
        InProgress,
        Done,
    }

    public static class RepairApplicationStatusExtensions
    {
        public static string ToPrettyString(this RepairApplicationStatus status)
        {
            switch (status)
            {
                case RepairApplicationStatus.New:
                    return "Новая";
                case RepairApplicationStatus.Pending:
                    return "На рассмотрении";
                case RepairApplicationStatus.InProgress:
                    return "Выполняется";
                case RepairApplicationStatus.Done:
                    return "Завершена";
            }
            return "Статус не найден";
        }
    }
}
