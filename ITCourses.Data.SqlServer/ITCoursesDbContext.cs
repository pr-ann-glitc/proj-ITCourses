using Domain;
using Microsoft.EntityFrameworkCore;
namespace ITCourses.Data.SqlServer
{
    public class ITCoursesDbContext : DbContext
    {
        public ITCoursesDbContext(DbContextOptions<ITCoursesDbContext> options) : base(options)
        { }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentsAndCourses> StudentsAndCourses { get; set; }
        public DbSet<StudentsPaymentDetails> StudentsPaymentDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>()
               .HasOne(c => c.Teacher)
               .WithMany(t => t.Courses)
               .HasForeignKey(c => c.TeacherID)
               .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<StudentsAndCourses>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentsAndCourses)
                .HasForeignKey(sc => sc.StudentID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<StudentsAndCourses>()
               .HasOne(sc => sc.Course)
               .WithMany(c => c.StudentsAndCourses)
               .HasForeignKey(sc => sc.CourseID)
               .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<StudentsPaymentDetails>()
               .HasOne(spd => spd.Student)
               .WithOne(s => s.PaymentDetails)
               .HasForeignKey<StudentsPaymentDetails>(spd => spd.StudentID)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
