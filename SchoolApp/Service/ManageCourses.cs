using SchoolApp.Models;

namespace SchoolApp.Service;

public class ManageCourses
{
    private List<Course> _courses = new List<Course>();
    public void AddCourse(Course c)
    {
        _courses.Add(c);
    }

    public Course? FindCourse(string courseNumber)
    {
        foreach (var c in _courses)
        {
            if (c.CourseNumber == courseNumber)
                return c;
        }
        return null;
    }

    public void ListCourses()
    {
        foreach (var c in _courses)
        {
            Console.WriteLine(c.GetInfo());
        }
    }

    public void ListStudents()
    {
        foreach (var c in _courses)
        {
            foreach (var student in c.Students)
            {
                Console.WriteLine($"{student.GetInfo()}");
            }
        }
    }
}
