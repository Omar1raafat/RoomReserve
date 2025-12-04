using MediatR;
using RoomReserve.Contracts.Common; // Assuming CommandResult is in Common
using System.Security.Claims; // For ClaimsPrincipal

namespace RoomReserve.Contracts.Services.Commands.Bookings
{
    public class CancelBookingCommand : IRequest<CommandResult>
    {
        public int BookingId { get; }
        public int UserId { get; } // User ID of the person cancelling

        public CancelBookingCommand(int bookingId, int userId)
        {
            BookingId = bookingId;
            UserId = userId;
        }
    }
}
