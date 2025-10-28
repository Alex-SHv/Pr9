using System;

namespace Pr9
{
    class Program
    {
        static void Main()
        {
            NotificationService service = new NotificationService();

            service.AddNotification(new EmailNotification());
            service.AddNotification(new SmsNotification());
            service.AddNotification(new PushNotification());

            service.SendAll("Тестовое сообщение");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}