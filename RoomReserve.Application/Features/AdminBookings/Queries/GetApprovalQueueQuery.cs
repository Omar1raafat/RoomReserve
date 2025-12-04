using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;

namespace RoomReserve.Application.Features.AdminBookings.Queries
{
    public class GetApprovalQueueQuery : IRequest<IEnumerable<ApprovalQueueItemDto>>
    {
    }
}
