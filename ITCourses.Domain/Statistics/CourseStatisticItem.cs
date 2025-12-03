namespace Domain.Statistics
{
    public record CourseStatisticItem
    {
        public required CourseStatus Status {get; set;}
        public required int Count { get; set;}
    }
}
