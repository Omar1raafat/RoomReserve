// RoomReserve.Application/Features/Auth/Commands/ForgotPasswordCommand.cs
using MediatR;
using RoomReserve.Contracts.DTOs.Auth;

namespace RoomReserve.Contracts.Services.Commands.Auth
{
    public class ForgotPasswordCommand : IRequest<bool>
    {
        public ForgotPasswordDto ForgotPasswordDto { get; }

        public ForgotPasswordCommand(ForgotPasswordDto forgotPasswordDto)
        {
            ForgotPasswordDto = forgotPasswordDto;
        }
    }
}
