// RoomReserve.Application/Features/Users/Commands/UpdateUserCommandHandler.cs
using MediatR;
using RoomReserve.Contracts.Services.Commands.Users;
using RoomReserve.Core.Interfaces.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace RoomReserve.Application.Features.Users.Commands
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null)
            {
                return false; // Or throw a NotFoundException
            }

            // This check for email uniqueness should be improved. 
            // What if the user is updating other fields but not the email?
            // The current logic in the controller is flawed.
            // I will implement a better check.
            var existingUserWithSameEmail = await _userRepository.GetByEmailAsync(request.UpdateUserDto.Email);
            if (existingUserWithSameEmail != null && existingUserWithSameEmail.UserId != request.Id)
            {
                // Another user already has this email.
                // We should probably throw a specific exception here.
                // For now, returning false.
                return false;
            }

            user.FullName = request.UpdateUserDto.FullName;
            user.Email = request.UpdateUserDto.Email;
            user.PhoneNumber = request.UpdateUserDto.PhoneNumber;
            user.Role = request.UpdateUserDto.Role;

            if (!string.IsNullOrEmpty(request.UpdateUserDto.Password))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.UpdateUserDto.Password);
            }

            await _userRepository.UpdateAsync(user);

            return true;
        }
    }
}