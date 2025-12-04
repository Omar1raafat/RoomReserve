// RoomReserve.Application/Features/RecurringBookings/Commands/CancelRecurringBookingCommandHandler.cs
using MediatR;
using RoomReserve.Contracts.Services.Commands.RecurringBookings;
using RoomReserve.Core.Interfaces.Repositories;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using RoomReserve.Contracts.Enums;

namespace RoomReserve.Application.Features.RecurringBookings.Commands
{
    public class CancelRecurringBookingCommandHandler : IRequestHandler<CancelRecurringBookingCommand, CancelRecurringBookingResult>
    {
        private readonly IRecurringBookingRepository _recurringBookingRepository;

        public CancelRecurringBookingCommandHandler(IRecurringBookingRepository recurringBookingRepository)
        {
            _recurringBookingRepository = recurringBookingRepository;
        }

        public async Task<CancelRecurringBookingResult> Handle(CancelRecurringBookingCommand request, CancellationToken cancellationToken)
        {
            var recurringBooking = await _recurringBookingRepository.GetByIdAsync(request.RecurringBookingId);
            if (recurringBooking == null)
            {
                return new CancelRecurringBookingResult { IsSuccess = false, Message = "Recurring booking series not found." };
            }

            var userId = int.Parse(request.User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (recurringBooking.OrganizerUserId != userId && !request.User.IsInRole("Admin"))
            {
                return new CancelRecurringBookingResult { IsSuccess = false, Message = "You are not authorized to cancel this recurring booking series.", IsForbidden = true };
            }

            recurringBooking.Status = BookingStatus.Canceled;
            await _recurringBookingRepository.UpdateAsync(recurringBooking);

            return new CancelRecurringBookingResult { IsSuccess = true, Message = "Recurring booking series canceled." };
        }
    }
}
