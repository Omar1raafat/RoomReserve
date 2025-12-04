// RoomReserve.Application/Features/RecurringBookings/Commands/ApproveRecurringBookingCommand.cs
using MediatR;
using System.Collections.Generic;

namespace RoomReserve.Contracts.Services.Commands.RecurringBookings
{
    public class ApproveRecurringBookingCommand : IRequest<ApproveRecurringBookingResult>
    {
        public int RecurringBookingId { get; }

        public ApproveRecurringBookingCommand(int recurringBookingId)
        {
            RecurringBookingId = recurringBookingId;
        }
    }

    public class ApproveRecurringBookingResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<string> ConflictingDates { get; set; }
    }
}
