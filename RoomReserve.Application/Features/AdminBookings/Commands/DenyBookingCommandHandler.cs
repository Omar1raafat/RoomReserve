using MediatR;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Contracts.Enums;
using RoomReserve.Contracts.Services.Commands.AdminBooking;

namespace RoomReserve.Application.Features.AdminBookings.Commands
{
    public class DenyBookingCommandHandler : IRequestHandler<DenyBookingCommand, bool>
    {
        private readonly IBookingRepository _bookingRepository;

        public DenyBookingCommandHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<bool> Handle(DenyBookingCommand request, CancellationToken cancellationToken)
        {
            var booking = await _bookingRepository.GetByIdAsync(request.BookingId);
            if (booking == null)
            {
                return false;
            }

            if (booking.Status != BookingStatus.PendingApproval)
            {
                return false;
            }

            booking.Status = BookingStatus.Denied;
            booking.AdminDenialReason = request.Dto.AdminDenialReason;
            await _bookingRepository.UpdateAsync(booking);
            return true;
        }
    }
}
