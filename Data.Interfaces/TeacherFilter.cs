using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces
{
    public record TeacherFilter
    {
        public static TeacherFilter Empty => new();
        public List<int>? SelectedTeachersID { get; init; }
    }
}
