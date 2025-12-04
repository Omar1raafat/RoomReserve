using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;

namespace RoomReserve.Contracts.Services.Commands.AdminBooking
{
    public class DenyBookingCommand : IRequest<bool>
    {
        public int BookingId { get; }
        public DenyBookingDto Dto { get; }

        public DenyBookingCommand(int bookingId, DenyBookingDto dto)
        {
            BookingId = bookingId;
            Dto = dto;
        }
    }
}

