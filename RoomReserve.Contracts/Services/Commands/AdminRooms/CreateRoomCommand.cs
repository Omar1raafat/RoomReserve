using MediatR;
using RoomReserve.Contracts.DTOs.Rooms;

namespace RoomReserve.Contracts.Services.Commands.AdminRooms
{
    public class CreateRoomCommand : IRequest<int>
    {
        public string Name { get; }
        public string Location { get; }
        public int Capacity { get; }
        public string Equipment { get; }

        public CreateRoomCommand(string name, string location, int capacity, string equipment)
        {
            Name = name;
            Location = location;
            Capacity = capacity;
            Equipment = equipment;
        }
    }
}
