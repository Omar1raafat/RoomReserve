// Controllers/UsersController.cs
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomReserve.Contracts.Services.Commands.Users;
using RoomReserve.Application.Features.Users.Queries;
using RoomReserve.Contracts.DTOs.Users;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _mediator.Send(new GetUsersQuery());
        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserDto createUserDto)
    {
        try
        {
            var userDto = await _mediator.Send(new CreateUserCommand(createUserDto));
            return CreatedAtAction(nameof(GetUsers), new { id = userDto.UserId }, userDto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserDto updateUserDto)
    {
        var command = new UpdateUserCommand(id, updateUserDto);
        var result = await _mediator.Send(command);

        if (!result)
        {
            // This could be a not found, or a business rule violation (like duplicate email).
            // The handler should probably throw different exceptions to distinguish.
            // For now, I'll return a generic bad request, but this can be improved.
            return BadRequest("Failed to update user. The user may not exist or the email is already in use.");
        }

        return Ok(new { message = "User updated successfully." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        try
        {
            await _mediator.Send(new DeleteUserCommand(id));
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound("User not found.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}


