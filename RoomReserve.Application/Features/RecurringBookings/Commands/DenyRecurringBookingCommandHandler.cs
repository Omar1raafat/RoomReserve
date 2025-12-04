// RoomReserve.Application/Features/RecurringBookings/Commands/DenyRecurringBookingCommandHandler.cs
using MediatR;
using RoomReserve.Core.Interfaces.Repositories;
using System.Threading;
using System.Threading.Tasks;
using RoomReserve.Contracts.Enums;
using RoomReserve.Contracts.Services.Commands.RecurringBookings;

namespace RoomReserve.Application.Features.RecurringBookings.Commands
{
    public class DenyRecurringBookingCommandHandler : IRequestHandler<DenyRecurringBookingCommand, bool>
    {
        private readonly IRecurringBookingRepository _recurringBookingRepository;

        public DenyRecurringBookingCommandHandler(IRecurringBookingRepository recurringBookingRepository)
        {
            _recurringBookingRepository = recurringBookingRepository;
        }

        public async Task<bool> Handle(DenyRecurringBookingCommand request, CancellationToken cancellationToken)
        {
            var recurringBooking = await _recurringBookingRepository.GetByIdAsync(request.RecurringBookingId);
            if (recurringBooking == null)
            {
                return false;
            }

            recurringBooking.Status = BookingStatus.Denied;
            recurringBooking.AdminDenialReason = request.DenyDto.AdminDenialReason;
            
            await _recurringBookingRepository.UpdateAsync(recurringBooking);

            return true;
        }
    }
}
