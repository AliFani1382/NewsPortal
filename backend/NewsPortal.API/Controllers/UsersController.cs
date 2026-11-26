using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPortal.API.Extensions;
using NewsPortal.Application.DTOs.User;
using NewsPortal.Application.Service.User;
using NewsPortal.Domain.Constants;
using System.Security.Claims;

namespace NewsPortal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _userService.GetAllUsersAsync();
        return response.ToHttpResult();
    }

    [HttpPut("{id:int}/role")]
    public async Task<IActionResult> ChangeRole(
        int id,
        [FromBody] ChangeUserRoleDto dto)
    {
        if (!TryGetActingUserId(out var actingUserId))
        {
            return Unauthorized();
        }

        var response = await _userService.ChangeRoleAsync(
            id,
            dto,
            actingUserId);

        return response.ToHttpResult();
    }

    [HttpPut("{id:int}/active")]
    public async Task<IActionResult> SetActive(
        int id,
        [FromBody] SetUserActiveDto dto)
    {
        if (!TryGetActingUserId(out var actingUserId))
        {
            return Unauthorized();
        }

        var response = await _userService.SetActiveStatusAsync(
            id,
            dto.IsActive,
            actingUserId);

        return response.ToHttpResult();
    }

    private bool TryGetActingUserId(out int userId)
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return int.TryParse(claim, out userId);
    }
}
