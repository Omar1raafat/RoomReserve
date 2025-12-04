using MediatR;
using RoomReserve.Core.Entities;
using RoomReserve.Core.Interfaces.Repositories;
using System.Threading;
using System.Threading.Tasks;
using RoomReserve.Contracts.Enums;
using RoomReserve.Contracts.Services.Commands.Auth;

namespace RoomReserve.Application.Features.Auth.Commands
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, int>
    {
        private readonly IUserRepository _userRepository;

        public RegisterUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<int> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                FullName = request.RegisterDto.FullName,
                Email = request.RegisterDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.RegisterDto.Password),
                PhoneNumber = request.RegisterDto.PhoneNumber,
                Role = UserRole.Employee
            };

            await _userRepository.AddAsync(user);

            return user.UserId;
        }
    }
}
