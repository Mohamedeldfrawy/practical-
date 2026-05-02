using System.Collections.Generic;

class FakeDatabase
{
    private static FakeDatabase _instance;

    private List<string> data = new List<string>();

    // Constructor private
    private FakeDatabase() { }

    public static FakeDatabase GetInstance()
    {
        if (_instance == null)
        {
            _instance = new FakeDatabase();
        }
        return _instance;
    }

    public void Add(string item)
    {
        data.Add(item);
        Console.WriteLine($"Added: {item}");
    }

    public void ShowAll()
    {
        Console.WriteLine("\n Database Content");
        foreach (var item in data)
        {
            Console.WriteLine(item);
        }
    }
}

class Program
{
    static void Main()
    {
        var db1 = FakeDatabase.GetInstance();
        var db2 = FakeDatabase.GetInstance();

        db1.Add("Ali");
        db2.Add("Mohamed");
        db1.Add("Omar");

        db2.ShowAll();

        if (db1 == db2)
        {
            Console.WriteLine("\n Singleton  workking : same instance");
        }
        else
        {
            Console.WriteLine("\n Different instances (Error)");
        }
    }
}