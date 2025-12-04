using MediatR;
using RoomReserve.Contracts.Services.Commands.AdminBooking;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Contracts.Enums;

namespace RoomReserve.Application.Features.AdminBookings.Commands
{
    public class ApproveBookingCommandHandler : IRequestHandler<ApproveBookingCommand, bool>
    {
        private readonly IBookingRepository _bookingRepository;

        public ApproveBookingCommandHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<bool> Handle(ApproveBookingCommand request, CancellationToken cancellationToken)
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

            booking.Status = BookingStatus.Confirmed;
            await _bookingRepository.UpdateAsync(booking);
            return true;
        }
    }
}
