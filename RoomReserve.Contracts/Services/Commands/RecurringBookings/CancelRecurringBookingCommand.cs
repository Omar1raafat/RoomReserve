// RoomReserve.Application/Features/RecurringBookings/Commands/CancelRecurringBookingCommand.cs
using MediatR;
using System.Security.Claims;

namespace RoomReserve.Contracts.Services.Commands.RecurringBookings
{
    public class CancelRecurringBookingCommand : IRequest<CancelRecurringBookingResult>
    {
        public int RecurringBookingId { get; }
        public ClaimsPrincipal User { get; }

        public CancelRecurringBookingCommand(int recurringBookingId, ClaimsPrincipal user)
        {
            RecurringBookingId = recurringBookingId;
            User = user;
        }
    }

    public class CancelRecurringBookingResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public bool IsForbidden { get; set; }
    }
}
