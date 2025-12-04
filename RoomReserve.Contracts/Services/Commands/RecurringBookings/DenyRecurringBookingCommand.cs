// RoomReserve.Application/Features/RecurringBookings/Commands/DenyRecurringBookingCommand.cs
using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;

namespace RoomReserve.Contracts.Services.Commands.RecurringBookings
{
    public class DenyRecurringBookingCommand : IRequest<bool>
    {
        public int RecurringBookingId { get; }
        public AdminDenyDto DenyDto { get; }

        public DenyRecurringBookingCommand(int recurringBookingId, AdminDenyDto denyDto)
        {
            RecurringBookingId = recurringBookingId;
            DenyDto = denyDto;
        }
    }
}
