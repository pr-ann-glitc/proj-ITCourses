using Domain;
namespace Data.Interfaces
{
    public record CourseFilter
    {
        public static CourseFilter Empty  => new CourseFilter();
        public CourseStatus? Status { get; init; }
        public DateOnly? StartDate { get; init; }
        public DateOnly? EndDate { get; init; }
    }
}
