using ClassesLibr;
namespace Data.Interfaces
{
    public interface ITeachersRepository
    {
        void AddNewTeacher(Teacher teacher);
        Teacher GetByID(int id);
        List<Teacher> GetAllTeachers();
        bool Update(Teacher teacher);
        bool Delete(int id);
        List<Teacher> GetAllTeachers(TeacherFilter filter);
    }
}
