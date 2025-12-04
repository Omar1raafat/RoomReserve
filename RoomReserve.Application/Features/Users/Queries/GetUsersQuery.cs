using MediatR;
using RoomReserve.Contracts.DTOs.Users;

namespace RoomReserve.Application.Features.Users.Queries
{
    public class GetUsersQuery : IRequest<IEnumerable<UserDto>>
    {
    }
}
