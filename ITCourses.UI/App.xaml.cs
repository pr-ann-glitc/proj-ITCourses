using Data.Interfaces;
using Domain;
using ITCourses.Data.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Text;
using System.Windows;
namespace UICourses
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ICoursesRepository coursesRepository = null!;
        private ITeachersRepository teachersRepository = null!;
        private IStudentsRepository studentsRepository = null!;
        private ITCoursesDbContext _dbContext = null!;
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // 1. Чтение конфигурации из файла
            var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.database.json")
            .Build();
            // 2. Создание DbContext через фабрику
            var factory = new ITCoursesDbContextFactory();
            _dbContext = factory.CreateDbContext(configuration);
            // 3. ВАЖНО: Применение миграций автоматически при запуске
            _dbContext.Database.Migrate();
            // 4. Создание репозиториев на основе DbContext
            coursesRepository = new CoursesRepository(_dbContext);
            teachersRepository = new TeachersRepository(_dbContext);
            studentsRepository = new StudentsRepository(_dbContext);
            // 5. Заполнение тестовыми данными (только если БД пустая)
            SeedInitData();
            // 6. Запуск главного окна
            var mainwindow = new MainMenu(coursesRepository, teachersRepository, studentsRepository);
            mainwindow.Show();
        }
        protected override void OnExit(ExitEventArgs e)
        {
            // ВАЖНО: Освобождаем ресурсы DbContext при закрытии приложения
            _dbContext?.Dispose();
            base.OnExit(e);
        }
        private void SeedInitData()
        {
            // Проверяем, есть ли уже данные в БД
            if (coursesRepository.GetAll(CourseFilter.Empty).Any()
                || teachersRepository.GetAllTeachers(TeacherFilter.Empty).Any()
                || studentsRepository.GetAllStudents().Any())
            {
                return;
            }
            var random = new Random();

            var surnames = new[]
            {
                "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов", "Попов",
                "Васильев", "Новиков", "Фёдоров", "Морозов", "Волков", "Алексеев",
                "Лебедев", "Семёнов", "Егоров", "Павлов", "Козлов", "Степанов",
                "Николаев", "Орлов", "Андреев", "Макаров", "Никитин", "Захаров",
                "Зайцев", "Соловьёв", "Борисов", "Яковлев", "Григорьев", "Романов",
                "Воробьёв", "Сергеев", "Тихонов", "Максимов", "Белов", "Калинин",
                "Поляков", "Савельев", "Жуков", "Виноградов", "Богданов", "Власов",
                "Михайлов", "Тарасов", "Беляев", "Комаров", "Щербаков", "Данилов", "Баранов",
                "Герасимов"
            };
            var educations = new[]
            {
                "Высшее педагогическое образование",
                "Кандидат наук",
                "Доктор наук",
                "Магистр образования",
                "Профессиональная переподготовка"
            };

            var names = new[]
            {
                "Александр", "Максим", "Артём", "Михаил", "Иван",
                "Дмитрий", "Кирилл", "Даниил", "Андрей", "Егор",
                "Илья", "Алексей", "Матвей", "Тимофей", "Роман",
                "Владимир", "Ярослав", "Никита", "Денис", "Сергей",
                "Константин", "Павел", "Георгий", "Владислав", "Олег"
            };

            for (int i = 0; i < 50; i++)
            {
                string _sur = surnames[i];
                string _nam = names[random.Next(names.Length)];
                string surTranslit = Transliterate(_sur).ToLower();
                string namTranslit = Transliterate(_nam).ToLower();
                var teacher = new Teacher
                {
                    Surname = _sur,
                    Name = _nam,
                    Email = $"{surTranslit}{namTranslit}@university.ru",
                    Education = educations[random.Next(educations.Length)],
                    Courses = new List<Course>()
                };

                teachersRepository.AddNewTeacher(teacher);
            }
            var courseNames = new[]
            {
                "Программирование на C#", "Веб-разработка", "Базы данных",
                "Машинное обучение", "Мобильная разработка", "Тестирование ПО",
                "DevOps практики", "Frontend разработка", "Backend разработка",
                "Data Science", "Кибербезопасность", "UI/UX дизайн",
                "Разработка игр", "Cloud computing", "Blockchain технологии"
            };

            var days = new[]
            {
                "понедельник", "вторник", "среда", "четверг", "пятница", "суббота"
            };

            var descriptions = new[]
            {
                "Интенсивный курс для начинающих",
                "Продвинутый уровень для опытных разработчиков",
                "Практический курс с реальными проектами",
                "Теоретический курс с глубоким погружением",
                "Курс подготовки к сертификации"
            };

            var allTeachers = teachersRepository.GetAllTeachers(TeacherFilter.Empty);

            for (int i = 0; i < 25; i++)
            {
                var startTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(random.Next(9, 18)));
                var endTime = startTime.Add(TimeSpan.FromHours(random.Next(1, 4)));
                var startDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-random.Next(0, 180)));

                var course = new Course
                {
                    Name = courseNames[random.Next(courseNames.Length)],
                    Teacher = allTeachers[random.Next(allTeachers.Count)],
                    StartDate = startDate,
                    DateCreate = startDate.AddDays(random.Next(-4, 1)),
                    Duration = random.Next(1, 12),
                    Day = days[random.Next(days.Length)],
                    StartTime = startTime,
                    EndTime = endTime,
                    MaxStudents = random.Next(10, 30),
                    Description = descriptions[random.Next(descriptions.Length)],
                };
                course.Teacher.Courses.Add(course);
                coursesRepository.AddNewCourse(course);
            }





            var lastnames = new[]
            {
                "Александрович", "Алексеевич", "Анатольевич",
                "Андреевич", "Антонович", "Аркадьевич", "Артемович",
                "Борисович", "Вадимович", "Валентинович", "Валерьевич",
                "Васильевич", "Викторович", "Витальевич", "Владимирович",
                "Владиславович", "Вячеславович", "Олегович", "Георгиевич",
                "Григорьевич", "Данилович", "Денисович", "Дмитриевич", "Евгеньевич",
                "Егорович", "Иванович", "Игоревич", "Ильич", "Константинович", "Леонидович"
            };


            for (int i = 0; i < 50; i++)
            {
                string _sur = surnames[i];
                string _nam = names[random.Next(names.Length)];
                string surTranslit = Transliterate(_sur).ToLower();
                string namTranslit = Transliterate(_nam).ToLower();

                var student = new Student
                {
                    Surname = _sur,
                    FirstName = _nam,
                    LastName = lastnames[random.Next(lastnames.Length)],
                    PhoneNumber = "8912" + random.Next(1000000, 9999999).ToString(),
                    Email = $"{surTranslit}{namTranslit}@university.ru"
                };
                studentsRepository.AddNewStudent(student);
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
