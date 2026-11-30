using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Interfaces;

namespace Rumos.RecipeHub.WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/favorites")]
public sealed class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoritesController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<FavoriteDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FavoriteDto>>> GetMine()
        => Ok(await _favoriteService.GetMineAsync());
}
