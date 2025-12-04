// RoomReserve.Application/Features/Auth/Commands/LoginCommandHandler.cs
using MediatR;
using RoomReserve.Contracts.Services.Commands.Auth;
using RoomReserve.Contracts.DTOs.Auth;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Contracts.Interfaces.Services;
using BCrypt.Net;

namespace RoomReserve.Application.Features.Auth.Commands
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponseDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public LoginCommandHandler(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.LoginRequest.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.LoginRequest.Password, user.PasswordHash))
            {
                // In a real application, you might want to throw a specific exception
                // and handle it in a middleware to return a 401 Unauthorized response.
                // For simplicity, we'll return null and the controller will handle it.
                return null;
            }

            var token = _tokenService.CreateToken(user.UserId, user.Email, user.Role.ToString());

            return new LoginResponseDto
            {
                Token = token,
                User = new UserDto
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    Role = user.Role.ToString()
                }
            };
        }
    }
}