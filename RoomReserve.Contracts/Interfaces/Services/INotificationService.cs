using System.Threading.Tasks;

namespace RoomReserve.Contracts.Interfaces.Services
{
    public interface INotificationService
    {
        Task SendNotificationAsync(string to, string subject, string body);
        Task SendBookingConfirmationEmailAsync(string to, string subject, string body);
        Task SendBookingUpdateEmailAsync(string to, string subject, string body);
        Task SendBookingCancellationEmailAsync(string to, string subject, string body);
    }
}
