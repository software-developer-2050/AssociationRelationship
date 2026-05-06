// Students
Student s1 = new Student { StudentId = 1, StudentName = "Robin", StudentEmail = "abc@gmail.com" };
Student s2 = new Student { StudentId = 2, StudentName = "Ripon", StudentEmail = "abc@gmail.com" };

// Courses
Course c1 = new Course { CourseId = 101, CourseTitle = "C#", CourseFee = 25000 };
Course c2 = new Course { CourseId = 102, CourseTitle = "Database", CourseFee = 15000 };

EnrollmentCollection enrollmentCollection = new EnrollmentCollection();

enrollmentCollection.Add(new Enrollment { TakenBy = s1, EnrolledIn = c1, EnrollmentDate = DateTime.Now });
enrollmentCollection.Add(new Enrollment { TakenBy = s1, EnrolledIn = c2, EnrollmentDate = DateTime.Now });
enrollmentCollection.Add(new Enrollment { TakenBy = s2, EnrolledIn = c1, EnrollmentDate = DateTime.Now });

// Courses taken by Robin
Console.WriteLine("Courses taken by Robin:");
var courses = enrollmentCollection.GetCoursesByStudent(s1);
foreach (var course in courses)
{
    Console.WriteLine("- " + course.CourseTitle);
}

// Students taking C# course
Console.WriteLine("\nStudents taking C# course:");
var students = enrollmentCollection.GetStudentsByCourse(c1);
foreach (var student in students)
{
    Console.WriteLine("- " + student.StudentName);
}

// Count
Console.WriteLine($"\nTotal students in C# course: {students.Count}");



