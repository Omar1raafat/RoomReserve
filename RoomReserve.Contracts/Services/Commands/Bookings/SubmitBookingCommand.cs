using MediatR;
using RoomReserve.Contracts.DTOs.Bookings;

namespace RoomReserve.Contracts.Services.Commands.Bookings
{
    public class SubmitBookingCommand : IRequest<int>
    {
        public CreateBookingDto CreateBookingDto { get; }
        public int OrganizerId { get; }

        public SubmitBookingCommand(CreateBookingDto createBookingDto, int organizerId)
        {
            CreateBookingDto = createBookingDto;
            OrganizerId = organizerId;
        }
    }
}
