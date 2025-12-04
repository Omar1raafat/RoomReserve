// RoomReserve.Application/Features/Auth/Commands/ResetPasswordCommandHandler.cs
using MediatR;
using RoomReserve.Contracts.Services.Commands.Auth;
using RoomReserve.Core.Interfaces.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace RoomReserve.Application.Features.Auth.Commands
{
    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, bool>
    {
        private readonly IUserRepository _userRepository;

        public ResetPasswordCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByResetTokenAsync(request.ResetPasswordDto.Token);

            if (user == null || user.ResetTokenExpires < DateTime.UtcNow)
            {
                return false; // Invalid or expired token
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.ResetPasswordDto.Password);
            user.PasswordResetToken = null;
            user.ResetTokenExpires = null;

            await _userRepository.UpdateAsync(user);

            return true;
        }
    }
}
