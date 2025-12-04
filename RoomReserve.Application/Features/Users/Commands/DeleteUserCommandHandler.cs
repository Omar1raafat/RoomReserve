using MediatR;
using RoomReserve.Contracts.Services.Commands.Users;
using RoomReserve.Core.Entities;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Contracts.Enums;

namespace RoomReserve.Application.Features.Users.Commands
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand>
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }

            if (user.Role == UserRole.Admin)
            {
                var adminCount = await _userRepository.CountAsync(u => u.Role == UserRole.Admin);
                if (adminCount <= 1)
                {
                    throw new InvalidOperationException("Cannot delete the last admin account.");
                }
            }

            try
            {
                await _userRepository.DeleteAsync(user);
            }
            catch (Exception)
            {
                throw new InvalidOperationException("Cannot delete user. They are the organizer of one or more bookings.");
            }
        }
    }
}
