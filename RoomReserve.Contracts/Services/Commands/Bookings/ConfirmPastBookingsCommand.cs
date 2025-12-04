using MediatR;

namespace RoomReserve.Contracts.Services.Commands.Bookings
{
    public class ConfirmPastBookingsCommand : IRequest<int>
    {
    }
}
