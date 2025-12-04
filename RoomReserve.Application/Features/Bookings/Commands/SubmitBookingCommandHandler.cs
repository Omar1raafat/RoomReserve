using MediatR;
using RoomReserve.Contracts.Services.Commands.Bookings;
using RoomReserve.Core.Entities;
using RoomReserve.Core.Interfaces.Repositories;
using System.Threading;
using System.Threading.Tasks;
using RoomReserve.Contracts.Enums;

namespace RoomReserve.Application.Features.Bookings.Commands
{
    public class SubmitBookingCommandHandler : IRequestHandler<SubmitBookingCommand, int>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IRoomRepository _roomRepository;

        public SubmitBookingCommandHandler(IBookingRepository bookingRepository, IRoomRepository roomRepository)
        {
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
        }

        public async Task<int> Handle(SubmitBookingCommand request, CancellationToken cancellationToken)
        {
            var room = await _roomRepository.GetByIdAsync(request.CreateBookingDto.RoomId);
            if (room == null)
            {
                throw new System.Exception("Room not found");
            }

            var isAvailable = await _bookingRepository.IsRoomAvailableAsync(request.CreateBookingDto.RoomId, request.CreateBookingDto.StartTime, request.CreateBookingDto.EndTime);
            if (!isAvailable)
            {
                throw new System.Exception("Room not available for the selected time");
            }

            var booking = new Booking
            {
                Title = request.CreateBookingDto.Title,
                StartTime = request.CreateBookingDto.StartTime,
                EndTime = request.CreateBookingDto.EndTime,
                AttendeeEmails = request.CreateBookingDto.AttendeeEmails,
                RoomId = request.CreateBookingDto.RoomId,
                OrganizerUserId = request.OrganizerId,
                Status = BookingStatus.PendingApproval
            };

            await _bookingRepository.AddAsync(booking);

            return booking.BookingId;
        }
    }
}
