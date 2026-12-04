using System.ComponentModel.DataAnnotations;

namespace CrudPrac181126.Entity
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }
}
