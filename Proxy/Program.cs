using System;
using System.Collections.Generic;

interface IService
{
    void Run();
}

class RealService : IService
{
    public void Run()
    {
        Console.WriteLine(">> System is running...");
    }
}

class AccessProxy : IService
{
    private string username;
    private string password;

   
    private Dictionary<string, string> users = new Dictionary<string, string>()
    {
        {"admin", "1234"},
        {"user", "0000"}
    };

    private RealService real = new RealService();

    public AccessProxy(string username, string password)
    {
        this.username = username.ToLower();
        this.password = password;
    }

  
    public bool IsValid()
    {
        if (users.ContainsKey(username) && users[username] == password)
            return true;

        return false;
    }

    public void Run()
    {
        if (username == "admin")
        {
            Console.WriteLine("Access granted (Admin)");
            real.Run();
        }
        else
        {
            Console.WriteLine("Access limited (User)");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Login ===");

        while (true)
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Empty input, try again\n");
                continue;
            }

            AccessProxy proxy = new AccessProxy(username, password);

            if (!proxy.IsValid())
            {
                Console.WriteLine("Invalid username or password\n");
                continue;
            }

            Console.WriteLine("Login successful\n");
            proxy.Run();
            break;
        }
    }
}

