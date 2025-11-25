using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Statistics
{
    public record CourseStatisticItem
    {
        public required CourseStatus Status {get; set;}
        public required int Count { get; set;}
    }
}
