using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;
using RoomReserve.Core.Interfaces.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RoomReserve.Application.Features.Bookings.Queries
{
    public class GetPendingBookingsQueryHandler : IRequestHandler<GetPendingBookingsQuery, List<ApprovalQueueItemDto>>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IRecurringBookingRepository _recurringBookingRepository;

        public GetPendingBookingsQueryHandler(IBookingRepository bookingRepository, IRecurringBookingRepository recurringBookingRepository)
        {
            _bookingRepository = bookingRepository;
            _recurringBookingRepository = recurringBookingRepository;
        }

        public async Task<List<ApprovalQueueItemDto>> Handle(GetPendingBookingsQuery request, CancellationToken cancellationToken)
        {
            var individualBookings = await _bookingRepository.GetPendingApprovalsAsync();
            var recurringBookings = await _recurringBookingRepository.GetPendingApprovalsAsync();

            var pendingIndividualItems = individualBookings.Select(b => new ApprovalQueueItemDto
            {
                Type = "Individual",
                Id = b.BookingId,
                Title = b.Title,
                OrganizerName = b.Organizer?.FullName ?? "Unknown Organizer",
                RoomName = b.Room?.Name ?? "Unknown Room",
                StartDate = b.StartTime,
                Details = $"{b.Title} in {b.Room?.Name} by {b.Organizer?.FullName} from {b.StartTime:g} to {b.EndTime:g}",
                EndDate = b.EndTime
            });

            var pendingRecurringItems = recurringBookings.Select(rb => new ApprovalQueueItemDto
            {
                Type = "Recurring",
                Id = rb.RecurringBookingId,
                Title = rb.Title,
                OrganizerName = rb.Organizer?.FullName ?? "Unknown Organizer",
                RoomName = rb.Room?.Name ?? "Unknown Room",
                StartDate = rb.SeriesStartDate, // Use series start date for sorting
                Details = $"{rb.Title} in {rb.Room?.Name} by {rb.Organizer?.FullName} (Recurring: {rb.SeriesStartDate:d} - {rb.SeriesEndDate:d})",
                EndDate = rb.SeriesEndDate
            });

            return pendingIndividualItems.Concat(pendingRecurringItems)
                                         .OrderBy(item => item.StartDate)
                                         .ToList();
        }
    }
}
