using CookBook.Application.Services.Interfaces;
using CookBook.Contracts.Users.Requests;
using CookBook.Contracts.Users.Responses;
using CookBook.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponse>> GetById(Guid id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null) return NotFound();
        return Ok(MapToResponse(user));
    }

    [HttpPost]
    public async Task<ActionResult<UserResponse>> Register(CreateUserRequest request)
    {
        // Simple "Register" which creates a user via API
        try 
        {
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Role = "User" 
            };
    
            var created = await _userService.CreateUserAsync(user, request.Password);
            var response = MapToResponse(created);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (Exception ex)
        {
            // In a real app, use Middleware for error handling
            return BadRequest(ex.Message);
        }
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }
}
