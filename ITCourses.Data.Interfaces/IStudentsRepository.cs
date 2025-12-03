using Domain;
namespace Data.Interfaces
{
    public interface IStudentsRepository
    {
        void AddNewStudent(Student student);
        Student GetByID(int id);
        List<Student> GetAllStudents();
        bool Update(Student student);
        bool Delete(int id);
    }
}
