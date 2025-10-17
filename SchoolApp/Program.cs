using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using SchoolApp.Models;
using SchoolApp.Service;

namespace SchoolApp;

class Program
{
    static void Main()
    {
        var manager = new ManageCourses();
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("========== Kursadminstration ==========");
            Console.WriteLine("1. Lägg till kurs");
            Console.WriteLine("2. Lägg till student till kurs");
            Console.WriteLine("3. Lista av kurser");
            Console.WriteLine("4. Lista av studenter");
            Console.WriteLine("0. Avsluta Kursadministration.");
            Console.WriteLine("==========================================");
            Console.Write("Välj: ");
            string choice = Console.ReadLine()!;

            if (choice == "1")
            {
                AddCourse(manager);
            }
            else if (choice == "2")
            {
                AddStudentToCourse(manager);
            }
            else if (choice == "3")
            {
                manager.ListCourses();
                Pause();
            }
            else if (choice == "4")
            {
                manager.ListStudents();
                Pause();
            }
            else if (choice == "0")
            {
                running = false;
            }
            else
            {
                Console.WriteLine("Ogiltigt val. Skrev du fel?");
                Console.WriteLine("Var så god och försök igen.");
                Thread.Sleep(1000);
                Pause();
            }

            static void AddCourse(ManageCourses manager)
            {
                Console.WriteLine("Nuvarande kurser:");
                manager.ListCourses();

                Console.WriteLine("==========Skapa ny kurs==========");
                Console.Write("Kursnummer: ");
                string number = Console.ReadLine()!;
                Console.Write("Titel: ");
                string title = Console.ReadLine()!;

                var course = new Course(number, title);
                manager.AddCourse(course);

                Console.WriteLine("Kurs tillagd!");
                Pause();
            }

            static void AddStudentToCourse(ManageCourses manager)
            {
                Console.WriteLine("Tillgängliga kurser:");
                manager.ListCourses();

                Console.WriteLine("==========Välj Kurs==========");
                Console.Write("Kursnummer: ");
                string number = Console.ReadLine()!;

                var course = manager.FindCourse(number);

                if (course == null)
                {
                    Console.WriteLine("Kurs hittades ej.");
                    Console.WriteLine("Kontrollera stavning och försök igen.");
                    Thread.Sleep(1000);
                    Pause();
                    return;
                }
                Console.Write("StudentId: ");
                string id = Console.ReadLine()!;
                Console.Write("Förnamn: ");
                string first = Console.ReadLine()!;
                Console.Write("Efternamn: ");
                string last = Console.ReadLine()!;
                Console.Write("Telefonnummer: ");
                string phone = Console.ReadLine()!;

                var student = new Student(id, first, last, phone);
                course.AddStudent(student);

                Console.WriteLine("Student tillagd!");
                Pause();
            }

            static void Pause()
            {
                Console.WriteLine("==========================================");
                Console.WriteLine("Tryck valfri tangent för att fortsätta...");
                Console.ReadKey();
                Console.Clear();
            }
        }

    }
}
