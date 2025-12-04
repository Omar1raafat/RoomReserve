using MediatR;
using RoomReserve.Contracts.DTOs.Rooms;

namespace RoomReserve.Application.Features.AdminRooms.Queries
{
    public class GetAllRoomsQuery : IRequest<IEnumerable<RoomDto>>
    {
    }
}
