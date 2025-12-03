using Domain;
namespace Data.Interfaces
{
    public interface ITeachersRepository
    {
        void AddNewTeacher(Teacher teacher);
        Teacher GetByID(int id);
        bool Update(Teacher teacher);
        bool Delete(int id);
        List<Teacher> GetAllTeachers(TeacherFilter filter);
    }
}
