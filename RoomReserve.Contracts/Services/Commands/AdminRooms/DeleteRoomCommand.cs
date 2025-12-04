using MediatR;

namespace RoomReserve.Contracts.Services.Commands.AdminRooms
{
    public class DeleteRoomCommand : IRequest
    {
        public int RoomId { get; }

        public DeleteRoomCommand(int roomId)
        {
            RoomId = roomId;
        }
    }
}
