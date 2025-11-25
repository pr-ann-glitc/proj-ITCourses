using ClassesLibr;
using Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.InMemory
{
    public class InMemoryTeachers : ITeachersRepository
    {
        private readonly List<Teacher> _teachers;
        private static int _nId = 1;

        public InMemoryTeachers()
        {
            _teachers = new List<Teacher>();
            SeedData();
        }

        public void AddNewTeacher(Teacher teacher)
        {
            teacher.ID = _nId++;
            if (teacher  != null)
                _teachers.Add(teacher);
        }

        public Teacher GetByID(int id)
        {
            return _teachers.FirstOrDefault(c => c.ID == id);
        }

        public List<Teacher> GetAllTeachers()
        {
            return _teachers.ToList();
        }

        public bool Update(Teacher teacher)
        {
            if (teacher == null) return false;
            int index = _teachers.FindIndex(c => c.ID == teacher.ID);
            if (index >= 0)
            {
                _teachers[index].Surname = teacher.Surname;
                _teachers[index].Name = teacher.Name;
                _teachers[index].Email = teacher.Email;
                _teachers[index].Education = teacher.Education;
                return true;
            }
            return false;
        }

        public bool Delete(int id)
        {
            int index = _teachers.FindIndex(c => c.ID == id);
            if (index >= 0)
            {
                Teacher teacherToDelete = _teachers[index];

                if (teacherToDelete.Courses != null && teacherToDelete.Courses.Any())
                {
                    return false;
                }
               
                _teachers.RemoveAt(index);
                return true;
            }
            return false;
        }
        public List<Teacher> GetAllTeachers(TeacherFilter filter)
        {
            var result = _teachers.AsEnumerable();

            if (filter.SelectedTeachersID != null && filter.SelectedTeachersID.Any())
            {
                result = result.Where(t => filter.SelectedTeachersID.Contains(t.ID));
            }

            return result.ToList();
        }

        private void SeedData()
        {
            var educations = new[]
            {
                "Высшее педагогическое образование",
                "Кандидат наук",
                "Доктор наук",
                "Магистр образования",
                "Профессиональная переподготовка"
            };

            var surnames = new[]
            {
                "Иванов", "Петров", "Сидоров", "Кузнецов", "Смирнов",
                "Попов", "Васильев", "Фёдоров", "Михайлов", "Новиков"
            };

            var names = new[]
            {
                "Александр", "Алексей", "Андрей", "Дмитрий", "Евгений",
                "Максим", "Сергей", "Иван", "Михаил", "Владимир"
            };

            var random = new Random();

            
            for (int i = 0; i < 25; i++)
            {
                string _sur = surnames[random.Next(surnames.Length)];
                string _nam = names[random.Next(names.Length)];
                string surTranslit = Transliterate(_sur).ToLower();
                string namTranslit = Transliterate(_nam).ToLower();
                var teacher = new Teacher
                {
                    ID = _nId++,
                    Surname = _sur,
                    Name = _nam,
                    Email = $"{surTranslit}{namTranslit}@university.ru",
                    Education = educations[random.Next(educations.Length)],
                    Courses = new List<Course>()
                };

                _teachers.Add(teacher);
            }
        }
        private string Transliterate(string text)
        {
            var translitMap = new Dictionary<char, string>
            {
                {'а', "a"}, {'б', "b"}, {'в', "v"}, {'г', "g"}, {'д', "d"},
                {'е', "e"}, {'ё', "yo"}, {'ж', "zh"}, {'з', "z"}, {'и', "i"},
                {'й', "y"}, {'к', "k"}, {'л', "l"}, {'м', "m"}, {'н', "n"},
                {'о', "o"}, {'п', "p"}, {'р', "r"}, {'с', "s"}, {'т', "t"},
                {'у', "u"}, {'ф', "f"}, {'х', "kh"}, {'ц', "ts"}, {'ч', "ch"},
                {'ш', "sh"}, {'щ', "shch"}, {'ъ', ""}, {'ы', "y"}, {'ь', ""},
                {'э', "e"}, {'ю', "yu"}, {'я', "ya"},
                {'А', "A"}, {'Б', "B"}, {'В', "V"}, {'Г', "G"}, {'Д', "D"},
                {'Е', "E"}, {'Ё', "Yo"}, {'Ж', "Zh"}, {'З', "Z"}, {'И', "I"},
                {'Й', "Y"}, {'К', "K"}, {'Л', "L"}, {'М', "M"}, {'Н', "N"},
                {'О', "O"}, {'П', "P"}, {'Р', "R"}, {'С', "S"}, {'Т', "T"},
                {'У', "U"}, {'Ф', "F"}, {'Х', "Kh"}, {'Ц', "Ts"}, {'Ч', "Ch"},
                {'Ш', "Sh"}, {'Щ', "Shch"}, {'Ъ', ""}, {'Ы', "Y"}, {'Ь', ""},
                {'Э', "E"}, {'Ю', "Yu"}, {'Я', "Ya"}
            };

            var result = new StringBuilder();
            foreach (char c in text)
            {
                if (translitMap.TryGetValue(c, out string translit))
                {
                    result.Append(translit);
                }
                else
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }
    }
}

