using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Statistics
{
    public record TeacherStatisticItem
    {
        public required int TeacherID { get; set; }
        public required string TeacherName { get; set; }
        public required int CourseCount { get; set; }
    }
}
