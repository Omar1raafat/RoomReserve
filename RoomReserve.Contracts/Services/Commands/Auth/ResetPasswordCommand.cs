// RoomReserve.Application/Features/Auth/Commands/ResetPasswordCommand.cs
using MediatR;
using RoomReserve.Contracts.DTOs.Auth;

namespace RoomReserve.Contracts.Services.Commands.Auth
{
    public class ResetPasswordCommand : IRequest<bool>
    {
        public ResetPasswordDto ResetPasswordDto { get; }

        public ResetPasswordCommand(ResetPasswordDto resetPasswordDto)
        {
            ResetPasswordDto = resetPasswordDto;
        }
    }
}
