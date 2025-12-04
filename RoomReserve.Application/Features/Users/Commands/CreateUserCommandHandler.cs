using MediatR;
using RoomReserve.Contracts.Services.Commands.Users;
using RoomReserve.Contracts.DTOs.Users;
using RoomReserve.Core.Entities;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Contracts.Enums;

namespace RoomReserve.Application.Features.Users.Commands
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUserRepository _userRepository;

        public CreateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var existingUser = await _userRepository.GetByEmailAsync(request.CreateUserDto.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Email already exists.");
            }

            var user = new User
            {
                FullName = request.CreateUserDto.FullName,
                Email = request.CreateUserDto.Email,
                PhoneNumber = request.CreateUserDto.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.CreateUserDto.Password),
                Role = request.CreateUserDto.Role
            };

            await _userRepository.AddAsync(user);

            return new UserDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role
            };
        }
    }
}
