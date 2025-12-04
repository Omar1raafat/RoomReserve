// RoomReserve.Application/Features/Users/Commands/UpdateUserCommand.cs
using MediatR;
using RoomReserve.Contracts.DTOs.Users;

namespace RoomReserve.Contracts.Services.Commands.Users
{
    public class UpdateUserCommand : IRequest<bool>
    {
        public int Id { get; }
        public UpdateUserDto UpdateUserDto { get; }

        public UpdateUserCommand(int id, UpdateUserDto updateUserDto)
        {
            Id = id;
            UpdateUserDto = updateUserDto;
        }
    }
}