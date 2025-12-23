
namespace Domain
{
    public class StudentsAndCourses
    {
        public int StudentsAndCoursesID { get; set; }
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
        public int StudentID { get; set; }
        public int CourseID { get; set; }

        public string SeeAllStudents
        {
            get { return $"{Student.Surname} {Student.FirstName} {Student.LastName}"; }
        }
    }
}
