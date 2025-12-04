// RoomReserve.Application/Features/Auth/Commands/ForgotPasswordCommandHandler.cs
using MediatR;
using RoomReserve.Contracts.Services.Commands.Auth;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Contracts.Interfaces.Services;
using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace RoomReserve.Application.Features.Auth.Commands
{
    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly INotificationService _notificationService;

        public ForgotPasswordCommandHandler(IUserRepository userRepository, INotificationService notificationService)
        {
            _userRepository = userRepository;
            _notificationService = notificationService;
        }

        public async Task<bool> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.ForgotPasswordDto.Email);
            if (user != null)
            {
                // Generate a password reset token
                var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
                user.PasswordResetToken = token;
                user.ResetTokenExpires = DateTime.UtcNow.AddHours(1); // Token expires in 1 hour

                await _userRepository.UpdateAsync(user);

                // Send the password reset link to the user's email
                // In a real app, you'd construct a URL with this token
                var resetLink = $"https://your-frontend-app/reset-password?token={token}";
                
                // For now, we'll just "send" it by logging it.
                // In a real app, this would use an email service.
                await _notificationService.SendNotificationAsync(user.Email, "Password Reset", $"Click here to reset your password: {resetLink}");
            }

            // Always return true to prevent email enumeration attacks
            return true;
        }
    }
}
