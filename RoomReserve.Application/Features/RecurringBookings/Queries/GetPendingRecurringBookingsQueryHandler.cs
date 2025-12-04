// RoomReserve.Application/Features/RecurringBookings/Queries/GetPendingRecurringBookingsQueryHandler.cs
using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;
using RoomReserve.Core.Interfaces.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RoomReserve.Application.Features.RecurringBookings.Queries
{
    public class GetPendingRecurringBookingsQueryHandler : IRequestHandler<GetPendingRecurringBookingsQuery, List<RecurringBookingDetailsDto>>
    {
        private readonly IRecurringBookingRepository _recurringBookingRepository;

        public GetPendingRecurringBookingsQueryHandler(IRecurringBookingRepository recurringBookingRepository)
        {
            _recurringBookingRepository = recurringBookingRepository;
        }

        public async Task<List<RecurringBookingDetailsDto>> Handle(GetPendingRecurringBookingsQuery request, CancellationToken cancellationToken)
        {
            var recurringBookings = await _recurringBookingRepository.GetPendingApprovalsAsync();

            return recurringBookings.Select(rb => new RecurringBookingDetailsDto
            {
                RecurringBookingId = rb.RecurringBookingId,
                Title = rb.Title,
                AttendeeEmails = rb.AttendeeEmails,
                RecurrenceType = rb.RecurrenceType,
                SeriesStartDate = rb.SeriesStartDate,
                SeriesEndDate = rb.SeriesEndDate,
                Status = rb.Status,
                OrganizerUserId = rb.OrganizerUserId,
                OrganizerName = rb.Organizer.FullName,
                RoomId = rb.RoomId,
                RoomName = rb.Room.Name
            }).ToList();
        }
    }
}
