using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITCourses.Domain
{
    public class StudentDisplay : INotifyPropertyChanged
    {
        private readonly Student _student;
        private bool _isSelected;

        public StudentDisplay(Student student)
        {
            _student = student;
        }

        public Student Student => _student;

        public int ID => _student.ID;
        public string Surname => _student.Surname;
        public string FirstName => _student.FirstName;
        public string LastName => _student.LastName;
        public string SeeStudent => $"{Surname} {FirstName} {LastName}";

        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Student GetStudent()
        {
            return _student;
        }
    }
}
