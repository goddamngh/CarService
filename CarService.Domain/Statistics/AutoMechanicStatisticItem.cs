using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarService.Domain.Statistics
{
    public record AutoMechanicStatisticItem
    {
        public required Guid ID { get; set; }
        public string Name { get; set; }
        public required int Count { get; set; }
    }
}
