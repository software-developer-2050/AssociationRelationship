public class Student
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;

    public string StudentAddress { get; set; } = string.Empty;

    public string StudentEmail { get; set; } = string.Empty;

    public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public Student()
    {

    }
}
