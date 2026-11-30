using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rumos.RecipeHub.Domain.Constants;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Interfaces;

namespace Rumos.RecipeHub.WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UserReadDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserReadDto>>> GetAll()
        => Ok(await _userService.GetAllAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType<UserReadDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserReadDto>> GetById(int id)
        => Ok(await _userService.GetByIdAsync(id));

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(int id, UserUpdateDto request)
    {
        await _userService.UpdateAsync(id, request);
        return NoContent();
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPut("{id:int}/block")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SetBlocked(int id, BlockUserDto request)
    {
        await _userService.SetBlockedAsync(id, request);
        return NoContent();
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _userService.DeleteAsync(id);
        return NoContent();
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPut("{id:int}/role")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeRole(int id, ChangeRoleDto request)
    {
        await _userService.ChangeRoleAsync(id, request);
        return NoContent();
    }
}
