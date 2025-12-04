using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;
using System.Collections.Generic;

namespace RoomReserve.Application.Features.Bookings.Queries
{
    public class GetAllBookingsQuery : IRequest<List<BookingDetailsDto>>
    {
    }
}
