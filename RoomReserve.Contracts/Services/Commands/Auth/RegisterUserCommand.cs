using MediatR;
using RoomReserve.Contracts.DTOs.Auth;

namespace RoomReserve.Contracts.Services.Commands.Auth
{
    public class RegisterUserCommand : IRequest<int>
    {
        public RegisterDto RegisterDto { get; }

        public RegisterUserCommand(RegisterDto registerDto)
        {
            RegisterDto = registerDto;
        }
    }
}