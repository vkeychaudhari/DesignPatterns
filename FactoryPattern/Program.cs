using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            INotification notification = NotificationFactory.CreateNotification("email");

            notification.Send("Your attendance report is ready.");
        }
    }

    // Interface
    public interface INotification
    {
        void Send(string message);
    }

    //Concrete Class

    public class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email sent: {message}");
        }
    }

    public class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS sent: {message}");
        }
    }

    public class WhatsAppNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"WhatsApp message sent: {message}");
        }
    }

    // Factory

    public static class NotificationFactory
    {
        public static INotification CreateNotification(string type)
        {
            switch (type.ToLower())
            {
                case "email":
                    return new EmailNotification();

                case "sms":
                    return new SmsNotification();

                case "whatsapp":
                    return new WhatsAppNotification();

                default:
                    throw new ArgumentException("Invalid notification type");
            }
        }
    }


}
