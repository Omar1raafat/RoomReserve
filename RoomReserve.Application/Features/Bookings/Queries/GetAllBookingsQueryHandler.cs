using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;
using RoomReserve.Core.Interfaces.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RoomReserve.Application.Features.Bookings.Queries
{
    public class GetAllBookingsQueryHandler : IRequestHandler<GetAllBookingsQuery, List<BookingDetailsDto>>
    {
        private readonly IBookingRepository _bookingRepository;

        public GetAllBookingsQueryHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<List<BookingDetailsDto>> Handle(GetAllBookingsQuery request, CancellationToken cancellationToken)
        {
            var bookings = await _bookingRepository.GetAllAsync();

            return bookings.Select(b => new BookingDetailsDto
            {
                BookingId = b.BookingId,
                RoomId = b.RoomId,
                OrganizerUserId = b.OrganizerUserId,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                Status = b.Status,
                Title = b.Title,
                AttendeeEmails = b.AttendeeEmails,
                RoomName = b.Room?.Name,
                OrganizerName = b.Organizer?.FullName
            }).ToList();
        }
    }
}
