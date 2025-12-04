using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomReserve.Contracts.Services.Commands.Bookings;
using RoomReserve.Application.Features.Bookings.Queries;
using RoomReserve.Contracts.DTOs.Bookings;
using System.Security.Claims;
using System.Threading.Tasks;

namespace RoomReserve.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private int GetCurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingDto bookingDto)
        {
            var command = new SubmitBookingCommand(bookingDto, GetCurrentUserId());
            var bookingId = await _mediator.Send(command);
            return StatusCode(201, new { message = "Booking request submitted for approval.", bookingId });
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyBookings()
        {
            var query = new GetMyBookingsQuery(GetCurrentUserId());
            var bookings = await _mediator.Send(query);
            return Ok(bookings);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllBookings()
        {
            var query = new GetAllBookingsQuery();
            var bookings = await _mediator.Send(query);
            return Ok(bookings);
        }

        [HttpGet("dashboard")]
        [Authorize]
        public async Task<IActionResult> GetDashboardBookings([FromQuery] DateTime start, [FromQuery] DateTime end)
        {
            var query = new GetDashboardBookingsQuery(start, end);
            var bookings = await _mediator.Send(query);
            return Ok(bookings);
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingBookings()
        {
            var query = new GetPendingBookingsQuery();
            var bookings = await _mediator.Send(query);
            return Ok(bookings);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBooking(int id, UpdateBookingDto bookingDto)
        {
            var command = new UpdateBookingCommand(id, bookingDto, GetCurrentUserId());
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(new { message = "Booking not found or you don't have permission to update it." });
            }

            return Ok(new { message = "Booking updated successfully and is pending re-approval." });
        }

        [HttpDelete("{id}")]
        [Authorize] // Can be authorized for specific roles or just any logged in user
        public async Task<IActionResult> CancelBooking(int id)
        {
            var command = new CancelBookingCommand(id, GetCurrentUserId()); // Assuming GetCurrentUserId() exists and is appropriate
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                if (result.IsForbidden)
                {
                    return Forbid(result.Message);
                }
                return NotFound(result.Message);
            }

            return Ok(new { message = result.Message });
        }
    }
}