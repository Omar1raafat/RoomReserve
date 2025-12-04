using MediatR;
using RoomReserve.Contracts.Services.Commands.AdminRooms;
using RoomReserve.Core.Entities;
using RoomReserve.Core.Interfaces.Repositories;

namespace RoomReserve.Application.Features.AdminRooms.Commands
{
    public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, int>
    {
        private readonly IRoomRepository _roomRepository;

        public CreateRoomCommandHandler(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<int> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            var room = new Room
            {
                Name = request.Name,
                Location = request.Location,
                Capacity = request.Capacity,
                Equipment = request.Equipment
            };

            await _roomRepository.AddAsync(room);
            return room.RoomId;
        }
    }
}
