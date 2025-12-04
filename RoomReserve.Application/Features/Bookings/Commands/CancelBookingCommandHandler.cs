using MediatR;
using RoomReserve.Contracts.Services.Commands.Bookings;
using RoomReserve.Contracts.Common;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Contracts.Enums;
using System.Threading;
using System.Threading.Tasks;

namespace RoomReserve.Application.Features.Bookings.Commands
{
    public class CancelBookingCommandHandler : IRequestHandler<CancelBookingCommand, CommandResult>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IUserRepository _userRepository; // To check user role

        public CancelBookingCommandHandler(IBookingRepository bookingRepository, IUserRepository userRepository)
        {
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
        }

        public async Task<CommandResult> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
        {
            var booking = await _bookingRepository.GetByIdAsync(request.BookingId);

            if (booking == null)
            {
                return CommandResult.Failure("Booking not found.");
            }

            // Check if the user is the organizer or an admin
            var currentUser = await _userRepository.GetByIdAsync(request.UserId);
            if (currentUser == null)
            {
                return CommandResult.Forbidden("User not found."); // Should not happen if authenticated
            }

            if (booking.OrganizerUserId != request.UserId && currentUser.Role != UserRole.Admin)
            {
                return CommandResult.Forbidden("You do not have permission to cancel this booking.");
            }

            // Only allow cancellation if the booking is Confirmed or PendingApproval
            if (booking.Status == BookingStatus.Canceled || booking.Status == BookingStatus.Denied)
            {
                return CommandResult.Failure("Booking cannot be canceled as it is already in a final state.");
            }

            booking.Status = BookingStatus.Canceled;
            await _bookingRepository.UpdateAsync(booking);

            return CommandResult.Success("Booking canceled successfully.");
        }
    }
}
