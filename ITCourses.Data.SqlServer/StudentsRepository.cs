using Data.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITCourses.Data.SqlServer
{
    public class StudentsRepository : IStudentsRepository
    {
        private readonly ITCoursesDbContext _context;
        public StudentsRepository(ITCoursesDbContext context)
        {
            _context = context;
        }

        public void AddNewStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }
        public Student GetByID(int id)
        {
            return _context.Students.Include(s => s.StudentsAndCourses).Include(s => s.PaymentDetails).FirstOrDefault(s => s.ID == id);
        }
        public List<Student> GetAllStudents()
        {
            return _context.Students.Include(s => s.StudentsAndCourses).Include(s => s.PaymentDetails).ToList();
        }
        public bool Update(Student student)
        {
            var existing = _context.Students.Include(s => s.PaymentDetails) // Важно: включаем PaymentDetails
        .FirstOrDefault(s => s.ID == student.ID);
            if (existing == null) return false;
            existing.CopyFrom(student);
            if (student.PaymentDetails != null)
            {
                if (existing.PaymentDetails == null)
                {
                    existing.PaymentDetails = student.PaymentDetails;
                }
                else
                {
                    existing.PaymentDetails.CardNumber = student.PaymentDetails.CardNumber;
                    existing.PaymentDetails.ExpirationDate = student.PaymentDetails.ExpirationDate;
                    existing.PaymentDetails.CVV = student.PaymentDetails.CVV;
                    existing.PaymentDetails.SubscriptionStatus = student.PaymentDetails.SubscriptionStatus;
                }
            }
            _context.SaveChanges();
            return true;
        }
        public bool Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return false;
            _context.Students.Remove(student);
            _context.SaveChanges();
            return true;
        }
    }
}
