namespace SchoolApp.Models;

public class Teacher : Person
{
    public string Subject { get; set; } = "";
    public List<Course> Courses { get; } = new List<Course>();
    public Teacher(string firstName, string lastName)
        : base(firstName, lastName)
    {
        // Jag förstår helt ärligt inte
        // Varför jag behöver den här konstruktorn
        // Men jag fick det inte att funka utan den
        // Så den får bara vara tom
    }

    public override string GetInfo()
    {
        return $"Lärare: {FirstName} {LastName}, Ämne: {Subject}, Kurser: {Courses.Count}";
    }
}
