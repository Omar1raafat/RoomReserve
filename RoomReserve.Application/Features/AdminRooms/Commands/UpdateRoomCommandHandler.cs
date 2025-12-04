using MediatR;
using RoomReserve.Contracts.Services.Commands.AdminRooms;
using RoomReserve.Core.Interfaces.Repositories;

namespace RoomReserve.Application.Features.AdminRooms.Commands
{
    public class UpdateRoomCommandHandler : IRequestHandler<UpdateRoomCommand>
    {
        private readonly IRoomRepository _roomRepository;

        public UpdateRoomCommandHandler(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
        {
            var room = await _roomRepository.GetByIdAsync(request.RoomId);
            if (room == null)
            {
                throw new KeyNotFoundException("Room not found.");
            }

            room.Name = request.Name;
            room.Location = request.Location;
            room.Capacity = request.Capacity;
            room.Equipment = request.Equipment;

            await _roomRepository.UpdateAsync(room);
        }
    }
}
