using MediatR;
using RoomReserve.Contracts.DTOs.Rooms;
using RoomReserve.Core.Interfaces.Repositories;

namespace RoomReserve.Application.Features.AdminRooms.Queries
{
    public class GetAllRoomsQueryHandler : IRequestHandler<GetAllRoomsQuery, IEnumerable<RoomDto>>
    {
        private readonly IRoomRepository _roomRepository;

        public GetAllRoomsQueryHandler(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<IEnumerable<RoomDto>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken)
        {
            var rooms = await _roomRepository.GetAllAsync();
            return rooms.Select(r => new RoomDto
            {
                RoomId = r.RoomId,
                Name = r.Name,
                Location = r.Location,
                Capacity = r.Capacity,
                Equipment = r.Equipment
            });
        }
    }
}
