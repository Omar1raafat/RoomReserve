using MediatR;

namespace RoomReserve.Contracts.Services.Commands.AdminRooms
{
    public class UpdateRoomCommand : IRequest
    {
        public int RoomId { get; }
        public string Name { get; }
        public string Location { get; }
        public int Capacity { get; }
        public string Equipment { get; }

        public UpdateRoomCommand(int roomId, string name, string location, int capacity, string equipment)
        {
            RoomId = roomId;
            Name = name;
            Location = location;
            Capacity = capacity;
            Equipment = equipment;
        }
    }
}
