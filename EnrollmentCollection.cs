
    public class EnrollmentCollection
    {

    private List<Enrollment> enrollments = new List<Enrollment>();

    public void Add(Enrollment enrollment)
    {
        enrollments.Add(enrollment);
    }

    public List<Enrollment> Get()
    {
        return enrollments;
    }
    public List<Course> GetCoursesByStudent(Student student)
        {
            return enrollments
                .Where(e => e.TakenBy == student)
                .Select(e => e.EnrolledIn)
                .ToList();
        }

        public List<Student> GetStudentsByCourse(Course course)
        {
            return enrollments
                .Where(e => e.EnrolledIn == course)
                .Select(e => e.TakenBy)
                .ToList();
        }
}

