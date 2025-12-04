using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;
using RoomReserve.Core.Interfaces.Repositories;

namespace RoomReserve.Application.Features.AdminBookings.Queries
{
    public class GetApprovalQueueQueryHandler : IRequestHandler<GetApprovalQueueQuery, IEnumerable<ApprovalQueueItemDto>>
    {
        private readonly IBookingRepository _bookingRepository;

        public GetApprovalQueueQueryHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<IEnumerable<ApprovalQueueItemDto>> Handle(GetApprovalQueueQuery request, CancellationToken cancellationToken)
        {
            var pendingBookings = await _bookingRepository.GetPendingApprovalsAsync();
            var approvalQueueItems = new List<ApprovalQueueItemDto>();

            foreach (var booking in pendingBookings.Where(b => b.RecurringBookingId == null && b.EndTime > DateTime.UtcNow))
            {
                approvalQueueItems.Add(new ApprovalQueueItemDto
                {
                    Type = "Individual",
                    Id = booking.BookingId,
                    Title = booking.Title,
                    OrganizerName = booking.Organizer.FullName,
                    RoomName = booking.Room.Name,
                    StartDate = booking.StartTime,
                    Details = $"{booking.StartTime:g} - {booking.EndTime:t}",
                    EndDate = booking.EndTime
                });
            }

            // Note: Recurring bookings would need a separate repository method or extension
            // For now, focusing on individual bookings

            return approvalQueueItems.OrderBy(item => item.StartDate);
        }
    }
}
