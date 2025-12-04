using MediatR;

namespace RoomReserve.Contracts.Services.Commands.Users
{
    public class DeleteUserCommand : IRequest
    {
        public int UserId { get; }

        public DeleteUserCommand(int userId)
        {
            UserId = userId;
        }
    }
}
