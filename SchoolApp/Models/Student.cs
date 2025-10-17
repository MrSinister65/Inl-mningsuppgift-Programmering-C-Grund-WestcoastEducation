
namespace SchoolApp.Models;

public class Student : Person
{
    public string StudentId { get; set; }
    public Student(string studentId, string firstName, string lastName, string phoneNumber)
        : base(firstName, lastName, phoneNumber)
    {
        StudentId = studentId;
    }

    public override string GetInfo()
    {
        return $"Student {StudentId}: {FirstName} {LastName}, Tel: {Phone}";
    }
}
