namespace Pr9.Class
{
    class Program
    {
        static void Main()
        {
            NotificationService service = new NotificationService(3);

            service.AddNotification(new EmailNotification());
            service.AddNotification(new SmsNotification());
            service.AddNotification(new PushNotification());

            service.SendAll("Тестовое сообщение");
        }
    }
}