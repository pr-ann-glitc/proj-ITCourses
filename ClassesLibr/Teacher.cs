using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibr
{
    public class Teacher
    {
        public int ID { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();
        public string Email { get; set; }
        public string Education { get; set; }

        public string FullName { get { return $"{Surname} {Name}"; } }
        public Teacher() { }

        public Teacher(string surname, string name, string email, string education)
        {
            Surname = surname;
            Name = name;
            Email = email;
            Education = education;
            Courses = new List<Course>();
        }
    }
}
