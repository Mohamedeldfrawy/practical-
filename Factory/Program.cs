using System;

interface INotification
{
    void Send();
}

// Email
class EmailNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("Sending Email...");
    }
}

// SMS
class SMSNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("Sending SMS...");
    }
}

// Push
class PushNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("Sending Push Notification...");
    }
}

// Factory
class NotificationFactory
{
    public static INotification CreateNotification(string type)
    {
        type = type.ToLower();

        if (type == "email")
            return new EmailNotification();

        else if (type == "sms")
            return new SMSNotification();

        else if (type == "push")
            return new PushNotification();

        else
            return null;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Notification System ===");

        while (true)
        {
            Console.Write("\nEnter type (email / sms / push): ");
            string type = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(type))
            {
                Console.WriteLine("Empty input, try again.");
                continue;
            }

            INotification notification = NotificationFactory.CreateNotification(type);

            if (notification == null)
            {
                Console.WriteLine("Invalid type, try again.");
                continue;
            }

            Console.WriteLine("Notification created successfully");
            notification.Send();

            break; 
        }
    }
}