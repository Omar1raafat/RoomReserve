// Controllers/RecurringBookingsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Linq;
using RoomReserve.Contracts.Services.Commands.RecurringBookings;
using RoomReserve.Contracts.DTOs.Bookings;
using MediatR;

[Route("api/recurring-bookings")]
[ApiController]
[Authorize]
public class RecurringBookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RecurringBookingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{id}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApproveRecurringBooking(int id)
    {
        var command = new ApproveRecurringBookingCommand(id);
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Message);
        }

        if (result.ConflictingDates != null && result.ConflictingDates.Any())
        {
            return StatusCode(207, new { message = result.Message, conflictingDates = result.ConflictingDates });
        }

        return Ok(new { message = result.Message });
    }

    [HttpPost("{id}/deny")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DenyRecurringBooking(int id, [FromBody] AdminDenyDto denyDto)
    {
        var command = new DenyRecurringBookingCommand(id, denyDto);
        var result = await _mediator.Send(command);

        if (!result)
        {
            return NotFound("Recurring booking series not found.");
        }

        return Ok(new { message = "Recurring booking series denied." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelRecurringBooking(int id)
    {
        var command = new CancelRecurringBookingCommand(id, User);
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

