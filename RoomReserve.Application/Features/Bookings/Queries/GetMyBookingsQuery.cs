using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;

namespace RoomReserve.Application.Features.Bookings.Queries
{
    public class GetMyBookingsQuery : IRequest<IEnumerable<BookingDetailsDto>>
    {
        public int UserId { get; }

        public GetMyBookingsQuery(int userId)
        {
            UserId = userId;
        }
    }
}
