public class Course
{
    public int CourseId { get; set; }

    public string CourseTitle { get; set; } = string.Empty;

    public decimal CourseFee { get; set; }

    public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public Course()
    {

    }
}
