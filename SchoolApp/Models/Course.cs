namespace SchoolApp.Models;

public class Course
{
    public string CourseNumber { get; set; }
    public string Title { get; set; }
    public int LengthInDays { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public List<Student> Students { get; } = new List<Student>();

    public Course(string courseNumber, string title)
    {
        CourseNumber = courseNumber;
        Title = title;
    }

    public void AddStudent(Student student)
    {
        Students.Add(student);
    }

    public string GetInfo()
    {
        return $"{CourseNumber} - {Title}, {Students.Count} studenter";
    }
}
