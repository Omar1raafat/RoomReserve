using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;
using System;
using System.Collections.Generic;

namespace RoomReserve.Application.Features.Bookings.Queries
{
    public class GetDashboardBookingsQuery : IRequest<List<BookingDetailsDto>>
    {
        public DateTime Start { get; }
        public DateTime End { get; }

        public GetDashboardBookingsQuery(DateTime start, DateTime end)
        {
            Start = start;
            End = end;
        }
    }
}
