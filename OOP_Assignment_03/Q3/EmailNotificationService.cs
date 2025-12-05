using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_03.Q3
{
    internal class EmailNotificationService : INotificationService

    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Email Sent to: {recipient} , Message: {message}"); ;
        }
    }
}
