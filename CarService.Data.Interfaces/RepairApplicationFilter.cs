using CarService.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarService.Data.Interfaces
{
    public record RepairApplicationFilter
    {
        public static RepairApplicationFilter Empty => new();

        public DateTime? StartDate { get; init; }
        public DateTime? EndDate { get; init; }
        public Guid? AutoMechanic { get; init; }

    }
}
