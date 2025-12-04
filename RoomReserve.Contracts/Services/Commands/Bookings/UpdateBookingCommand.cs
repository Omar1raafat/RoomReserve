using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;

namespace RoomReserve.Contracts.Services.Commands.Bookings
{
    public class UpdateBookingCommand : IRequest<bool>
    {
        public int BookingId { get; }
        public UpdateBookingDto Dto { get; }
        public int CurrentUserId { get; }

        public UpdateBookingCommand(int bookingId, UpdateBookingDto dto, int currentUserId)
        {
            BookingId = bookingId;
            Dto = dto;
            CurrentUserId = currentUserId;
        }
    }
}
