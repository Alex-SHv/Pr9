using System;

namespace Pr9
{
    public class PushNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"Push-уведомление отправлено: {message}");
        }
    }
}
