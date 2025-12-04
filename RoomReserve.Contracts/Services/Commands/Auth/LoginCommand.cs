// RoomReserve.Application/Features/Auth/Commands/LoginCommand.cs
using MediatR;
using RoomReserve.Contracts.DTOs.Auth;

namespace RoomReserve.Contracts.Services.Commands.Auth
{
    public class LoginCommand : IRequest<LoginResponseDto>
    {
        public LoginDto LoginRequest { get; }

        public LoginCommand(LoginDto loginRequest)
        {
            LoginRequest = loginRequest;
        }
    }
}