using RoomReserve.Contracts.Interfaces.Services;
using System;
using System.Threading.Tasks;

namespace RoomReserve.Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        public Task SendBookingConfirmationEmailAsync(string to, string subject, string body)
        {
            Console.WriteLine($"Email to: {to}, Subject: {subject}, Body: {body}");
            return Task.CompletedTask;
        }

        public Task SendBookingUpdateEmailAsync(string to, string subject, string body)
        {
            Console.WriteLine($"Email to: {to}, Subject: {subject}, Body: {body}");
            return Task.CompletedTask;
        }

        public Task SendBookingCancellationEmailAsync(string to, string subject, string body)
        {
            Console.WriteLine($"Email to: {to}, Subject: {subject}, Body: {body}");
            return Task.CompletedTask;
        }

        public Task SendNotificationAsync(string to, string subject, string body)
        {
            Console.WriteLine($"Notification to: {to}, Subject: {subject}, Body: {body}");
            return Task.CompletedTask;
        }
    }
}
