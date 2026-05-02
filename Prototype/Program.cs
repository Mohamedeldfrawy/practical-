using System;

class UniversityCard
{
    public string UniversityName { get; set; }
    public string Faculty { get; set; }
    public string AcademicYear { get; set; }

    public string StudentName { get; set; }
    public int StudentID { get; set; }

    public UniversityCard(string univ, string faculty, string year)
    {
        UniversityName = univ;
        Faculty = faculty;
        AcademicYear = year;
    }

    public UniversityCard Clone()
    {
        return (UniversityCard)this.MemberwiseClone();
    }

    public void PrintCard()
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine($"--- {UniversityName} ---");
        Console.WriteLine($"Faculty: {Faculty} | Year: {AcademicYear}");
        Console.WriteLine($"Student: {StudentName} | ID: {StudentID}");
        Console.WriteLine("------------------------------");
    }
}

class Program
{
    static void Main()
    {
        
        UniversityCard prototype = new UniversityCard(
            "Alexandria University",
            "Computer Science",
            "2024/2025"
        );

        Console.Write("Enter number of students: ");
        int count = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nStudent {i + 1}");

            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            
            UniversityCard student = prototype.Clone();
            student.StudentName = name;
            student.StudentID = id;

            student.PrintCard();
        }
    }
}