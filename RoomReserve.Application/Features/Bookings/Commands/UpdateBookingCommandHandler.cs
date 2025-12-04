using MediatR;
using RoomReserve.Contracts.Services.Commands.Bookings;
using RoomReserve.Core.Interfaces.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace RoomReserve.Application.Features.Bookings.Commands
{
    public class UpdateBookingCommandHandler : IRequestHandler<UpdateBookingCommand, bool>
    {
        private readonly IBookingRepository _bookingRepository;

        public UpdateBookingCommandHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<bool> Handle(UpdateBookingCommand request, CancellationToken cancellationToken)
        {
            if (request.Dto.StartTime < DateTime.UtcNow)
            {
                throw new Exception("Cannot book meeting in the past");
            }

            var isAvailable = await _bookingRepository.IsRoomAvailableAsync(request.Dto.RoomId, request.Dto.StartTime, request.Dto.EndTime, request.BookingId);
            if (!isAvailable)
            {
                throw new Exception("Room not available at that time");
            }

            var booking = await _bookingRepository.GetByIdAsync(request.BookingId);
            if (booking == null)
            {
                return false;
            }

            if (booking.OrganizerUserId != request.CurrentUserId)
            {
                // Optionally, add admin role check here
                return false; // Forbidden
            }

            booking.Title = request.Dto.Title;
            booking.StartTime = request.Dto.StartTime;
            booking.EndTime = request.Dto.EndTime;
            booking.RoomId = request.Dto.RoomId;
            booking.AttendeeEmails = request.Dto.AttendeeEmails;
            booking.Status = Contracts.Enums.BookingStatus.PendingApproval; // Re-approval might be needed

            await _bookingRepository.UpdateAsync(booking);
            return true;
        }
    }
}
