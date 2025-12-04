using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomReserve.Contracts.Services.Commands.AdminBooking;
using RoomReserve.Contracts.Services.Commands.Bookings;
using RoomReserve.Application.Features.AdminBookings.Queries;
using RoomReserve.Contracts.DTOs.Bookings;

namespace RoomReserve.Api.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("approval-queue")]
        public async Task<IActionResult> GetApprovalQueue()
        {
            var query = new GetApprovalQueueQuery();
            var approvalQueue = await _mediator.Send(query);
            return Ok(approvalQueue);
        }

        [HttpPost("bookings/{id}/approve")]
        public async Task<IActionResult> ApproveBooking(int id)
        {
            var command = new ApproveBookingCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(new { message = "Booking not found or not pending approval." });
            }

            return Ok(new { message = "Booking approved successfully." });
        }


        [HttpPost("bookings/{id}/deny")]
        public async Task<IActionResult> DenyBooking(int id, [FromBody] DenyBookingDto reason)
        {
            var command = new DenyBookingCommand(id, reason);
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(new { message = "Booking not found or not pending approval." });
            }

            return Ok(new { message = "Booking denied successfully." });
        }

        [HttpPost("confirm-past-bookings")]
        public async Task<IActionResult> ConfirmPastPendingBookings()
        {
            var command = new ConfirmPastBookingsCommand();
            var count = await _mediator.Send(command);
            return Ok(new { message = $"{count} past pending bookings have been automatically confirmed." });
        }
    }
}
