using MediatR;

namespace RoomReserve.Contracts.Services.Commands.AdminBooking
{
    public class ApproveBookingCommand : IRequest<bool>
    {
        public int BookingId { get; }

        public ApproveBookingCommand(int bookingId)
        {
            BookingId = bookingId;
        }
    }
}
