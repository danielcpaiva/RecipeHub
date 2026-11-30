using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rumos.RecipeHub.Domain.Constants;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Interfaces;

namespace Rumos.RecipeHub.WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/recipes")]
public sealed class RecipesController : ControllerBase
{
    private readonly IRecipeService _recipeService;
    private readonly ICommentService _commentService;
    private readonly IRatingService _ratingService;
    private readonly IFavoriteService _favoriteService;

    public RecipesController(
        IRecipeService recipeService,
        ICommentService commentService,
        IRatingService ratingService,
        IFavoriteService favoriteService)
    {
        _recipeService = recipeService;
        _commentService = commentService;
        _ratingService = ratingService;
        _favoriteService = favoriteService;
    }

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<RecipeReadDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RecipeReadDto>>> Search([FromQuery] RecipeSearchDto search)
        => Ok(await _recipeService.SearchAsync(search));

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet("all")]
    [ProducesResponseType<IReadOnlyList<RecipeReadDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<RecipeReadDto>>> GetAll()
        => Ok(await _recipeService.GetAllAsync());

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType<RecipeReadDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RecipeReadDto>> GetById(int id)
        => Ok(await _recipeService.GetByIdAsync(id));

    [HttpPost]
    [ProducesResponseType<RecipeReadDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RecipeReadDto>> Create(RecipeWriteDto request)
    {
        var recipe = await _recipeService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = recipe.Id }, recipe);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(int id, RecipeWriteDto request)
    {
        await _recipeService.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(int id)
    {
        await _recipeService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id:int}/submit")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Submit(int id)
    {
        await _recipeService.SubmitAsync(id);
        return NoContent();
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost("{id:int}/approve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Approve(int id)
    {
        await _recipeService.ApproveAsync(id);
        return NoContent();
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost("{id:int}/reject")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Reject(int id, RejectRecipeDto request)
    {
        await _recipeService.RejectAsync(id, request);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("{id:int}/comments")]
    [ProducesResponseType<IReadOnlyList<CommentDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> GetComments(int id)
        => Ok(await _commentService.GetByRecipeAsync(id));

    [HttpPost("{id:int}/comments")]
    [ProducesResponseType<CommentDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CommentDto>> CreateComment(int id, CommentWriteDto request)
    {
        var comment = await _commentService.CreateAsync(id, request);
        return CreatedAtAction(nameof(GetComments), new { id }, comment);
    }

    [HttpDelete("{id:int}/comments/{commentId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteComment(int id, int commentId)
    {
        await _commentService.DeleteAsync(id, commentId);
        return NoContent();
    }

    [HttpPut("{id:int}/rating")]
    [ProducesResponseType<RecipeReadDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<RecipeReadDto>> Rate(int id, RatingWriteDto request)
        => Ok(await _ratingService.RateAsync(id, request));

    [HttpPut("{id:int}/favorite")]
    [ProducesResponseType<FavoriteDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<FavoriteDto>> AddFavorite(int id)
        => Ok(await _favoriteService.AddAsync(id));

    [HttpDelete("{id:int}/favorite")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveFavorite(int id)
    {
        await _favoriteService.RemoveAsync(id);
        return NoContent();
    }
}
