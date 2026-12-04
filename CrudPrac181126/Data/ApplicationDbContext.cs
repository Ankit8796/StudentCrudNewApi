using CrudPrac181126.Entity;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace CrudPrac181126.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions Options):base(Options)
        {
            
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Student>()
               .Property(s=>s.Gender)
               .HasConversion<string>();

            builder.Entity<StudentCourse>()
        .HasKey(sc => new { sc.StudentId, sc.CourseId });

            builder.Entity<StudentCourse>()
         .HasOne(ss => ss.Student)
        .WithMany(s => s.StudentCourses)
        .HasForeignKey(sc => sc.StudentId);

            builder.Entity<StudentCourse>()
                 .HasOne(ss => ss.Course)
                .WithMany(c => c.StudentCourses)
                .HasForeignKey(sc => sc.CourseId);
        }


    }
}
