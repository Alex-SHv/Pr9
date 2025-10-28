using System;

namespace Pr9
{
    public class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS отправлено: {message}");
        }
    }
}
