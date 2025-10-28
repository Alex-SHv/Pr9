using System;

namespace Pr9
{
    public class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email отправлен: {message}");
        }
    }
}
