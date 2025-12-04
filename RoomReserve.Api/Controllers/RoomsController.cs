using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomReserve.Contracts.Services.Commands.AdminRooms;
using RoomReserve.Application.Features.AdminRooms.Queries;
using RoomReserve.Contracts.DTOs.Rooms;

namespace RoomReserve.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoomsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoomsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetRooms()
        {
            var query = new GetAllRoomsQuery();
            var rooms = await _mediator.Send(query);
            return Ok(rooms);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateRoom(CreateRoomDto createRoomDto)
        {
            var command = new CreateRoomCommand(createRoomDto.Name, createRoomDto.Location, createRoomDto.Capacity, createRoomDto.Equipment);
            var roomId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetRooms), new { id = roomId }, new { roomId });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRoom(int id, CreateRoomDto updateRoomDto)
        {
            var command = new UpdateRoomCommand(id, updateRoomDto.Name, updateRoomDto.Location, updateRoomDto.Capacity, updateRoomDto.Equipment);
            await _mediator.Send(command);
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var command = new DeleteRoomCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
