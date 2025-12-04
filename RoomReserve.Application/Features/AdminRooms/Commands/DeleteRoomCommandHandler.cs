using MediatR;
using RoomReserve.Contracts.Services.Commands.AdminRooms;
using RoomReserve.Core.Interfaces.Repositories;

namespace RoomReserve.Application.Features.AdminRooms.Commands
{
    public class DeleteRoomCommandHandler : IRequestHandler<DeleteRoomCommand>
    {
        private readonly IRoomRepository _roomRepository;

        public DeleteRoomCommandHandler(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
        {
            var room = await _roomRepository.GetByIdAsync(request.RoomId);
            if (room == null)
            {
                throw new KeyNotFoundException("Room not found.");
            }

            await _roomRepository.DeleteAsync(request.RoomId);
        }
    }
}
