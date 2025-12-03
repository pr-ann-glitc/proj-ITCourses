namespace Data.Interfaces
{
    public record TeacherFilter
    {
        public static TeacherFilter Empty => new();
        public List<int>? SelectedTeachersID { get; init; }
    }
}
