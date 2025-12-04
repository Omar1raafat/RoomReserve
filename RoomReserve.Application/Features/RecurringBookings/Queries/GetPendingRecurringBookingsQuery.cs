// RoomReserve.Application/Features/RecurringBookings/Queries/GetPendingRecurringBookingsQuery.cs
using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;
using System.Collections.Generic;

namespace RoomReserve.Application.Features.RecurringBookings.Queries
{
    public class GetPendingRecurringBookingsQuery : IRequest<List<RecurringBookingDetailsDto>>
    {
    }
}
