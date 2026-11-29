using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Interfaces;

namespace NetflixWatchLists.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/watchlists")]
public sealed class WatchlistsController(IWatchlistService watchlistService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WatchlistSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WatchlistSummaryDto>>> GetAll(
        CancellationToken cancellationToken) =>
        Ok(await watchlistService.GetForUserAsync(GetCurrentUserId(), cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<WatchlistDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WatchlistDetailsDto>> GetById(
        int id,
        CancellationToken cancellationToken) =>
        Ok(await watchlistService.GetByIdForUserAsync(GetCurrentUserId(), id, cancellationToken));

    [HttpPost]
    [ProducesResponseType<WatchlistSummaryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WatchlistSummaryDto>> Create(
        [FromBody] CreateWatchlistRequest request,
        CancellationToken cancellationToken)
    {
        var watchlist = await watchlistService.CreateAsync(
            GetCurrentUserId(),
            request,
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = watchlist.Id }, watchlist);
    }

    [HttpPost("{watchlistId:int}/items/{mediaItemId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddMediaItem(
        int watchlistId,
        int mediaItemId,
        CancellationToken cancellationToken)
    {
        await watchlistService.AddMediaItemAsync(
            GetCurrentUserId(),
            watchlistId,
            mediaItemId,
            cancellationToken);
        return NoContent();
    }

    [HttpDelete("{watchlistId:int}/items/{mediaItemId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveMediaItem(
        int watchlistId,
        int mediaItemId,
        CancellationToken cancellationToken)
    {
        await watchlistService.RemoveMediaItemAsync(
            GetCurrentUserId(),
            watchlistId,
            mediaItemId,
            cancellationToken);
        return NoContent();
    }

    private int GetCurrentUserId()
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return int.TryParse(subject, NumberStyles.None, CultureInfo.InvariantCulture, out var userId) && userId > 0
            ? userId
            : throw new UnauthorizedAccessException("A valid user identifier is required.");
    }
}
