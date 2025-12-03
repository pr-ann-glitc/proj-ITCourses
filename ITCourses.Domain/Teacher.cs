namespace Domain
{
    public class Teacher
    {
        public int ID { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Education { get; set; }

        public string FullName { get { return $"{Surname} {Name}"; } }
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        public Teacher() { }

        public Teacher(string surname, string name, string email, string education)
        {
            Surname = surname;
            Name = name;
            Email = email;
            Education = education;
            Courses = new List<Course>();
        }

        public void CopyFrom(Teacher teacher)
        {
            Surname = teacher.Surname;
            Name = teacher.Name;
            Email = teacher.Email;
            Education = teacher.Education;
            Courses = teacher.Courses;
        }
    }
}
