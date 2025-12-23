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
            modelBuilder.Entity<StudentsAndCourses>(entity =>
            {
                entity.HasKey(e => e.StudentsAndCoursesID);

                entity.HasIndex(e => new { e.StudentID, e.CourseID })
                      .IsUnique();

                entity.HasOne(e => e.Student)
                      .WithMany(s => s.StudentsAndCourses)
                      .HasForeignKey(e => e.StudentID);

                entity.HasOne(e => e.Course)
                      .WithMany(c => c.StudentsAndCourses)
                      .HasForeignKey(e => e.CourseID);
            });
        }
    }
}
