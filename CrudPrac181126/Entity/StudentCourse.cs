using System.ComponentModel.DataAnnotations.Schema;

namespace CrudPrac181126.Entity
{
    public class StudentCourse
    {
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]

        public Student Student { get; set; } = default!;

        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; } = default!;



    }
}
