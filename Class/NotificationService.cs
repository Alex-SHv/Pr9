using System;

namespace Pr9
{ 
    public class NotificationService
    {
        private INotification[] notifications;   
        private int count = 0;                  

        public NotificationService(int capacity = 10)
        {
            notifications = new INotification[capacity];
        }

        public void AddNotification(INotification notification)
        {
            if (count < notifications.Length)
            {
                notifications[count] = notification;
                count++;
            }
            else
            {
                Console.WriteLine("Массив уведомлений переполнен!");
            }
        }

        public void SendAll(string message)
        {
            for (int i = 0; i < count; i++)
            {
                notifications[i].Send(message);
            }
        }
    }
}
