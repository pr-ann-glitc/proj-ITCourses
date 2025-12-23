using Domain;
namespace Data.Interfaces
{
    public interface ICoursesRepository
    {
        void AddNewCourse(Course course);
        Course GetByID(int id);
        bool Update(Course course);
        bool Delete(int id);
        bool RemoveStudentFromCourse(int studentid, int courseid);
        bool AddStudentToCourse(StudentsAndCourses studentCourse);

        List<Course> GetAll(CourseFilter filter);
    }
}
