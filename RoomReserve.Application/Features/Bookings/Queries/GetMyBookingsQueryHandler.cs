using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;
using RoomReserve.Core.Interfaces.Repositories;

namespace RoomReserve.Application.Features.Bookings.Queries
{
    public class GetMyBookingsQueryHandler : IRequestHandler<GetMyBookingsQuery, IEnumerable<BookingDetailsDto>>
    {
        private readonly IBookingRepository _bookingRepository;

        public GetMyBookingsQueryHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<IEnumerable<BookingDetailsDto>> Handle(GetMyBookingsQuery request, CancellationToken cancellationToken)
        {
            var bookings = await _bookingRepository.GetByUserIdAsync(request.UserId);
            return bookings.Select(b => new BookingDetailsDto
            {
                BookingId = b.BookingId,
                RoomId = b.RoomId,
                RoomName = b.Room.Name,
                OrganizerUserId = b.OrganizerUserId,
                OrganizerName = b.Organizer.FullName,
                Title = b.Title,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                Status = b.Status,
            });
        }
    }
}
