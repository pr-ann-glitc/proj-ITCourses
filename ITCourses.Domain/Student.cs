namespace Domain
{
    public class Student
    {
        public int ID { get; set; }
        public string Surname { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public virtual ICollection<StudentsAndCourses> StudentsAndCourses { get; set; } = new List<StudentsAndCourses>();
        public virtual StudentsPaymentDetails? PaymentDetails { get; set; }

        public Student(string surname, string firstName, string lastName, string phoneNumber, string email)
        {
            Surname = surname;
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            Email = email;
        }

        public Student()
        { }

        public void CopyFrom(Student student)
        {
            Surname = student.Surname;
            FirstName = student.FirstName;
            LastName = student.LastName;
            PhoneNumber = student.PhoneNumber;
            Email = student.Email;
        }
    }
}
