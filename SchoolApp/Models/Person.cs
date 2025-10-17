namespace SchoolApp.Models;

public abstract class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Phone { get; set; } = "";
    public string PersonalNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string City { get; set; } = "";


    protected Person(string firstName, string lastName, string phoneNumber)
    {
        FirstName = firstName;
        LastName = lastName;
        Phone = phoneNumber;
    }
    protected Person(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public virtual string GetInfo()
    {
        return $"{FirstName} {LastName}, Tel: {Phone}, Personnummer: {PersonalNumber}, Adress: {Address}, {PostalCode} {City}";
    }
}
