using MediatR;
using RoomReserve.Contracts.DTOs.Users;

namespace RoomReserve.Contracts.Services.Commands.Users
{
    public class CreateUserCommand : IRequest<UserDto>
    {
        public CreateUserDto CreateUserDto { get; }

        public CreateUserCommand(CreateUserDto createUserDto)
        {
            CreateUserDto = createUserDto;
        }
    }
}
