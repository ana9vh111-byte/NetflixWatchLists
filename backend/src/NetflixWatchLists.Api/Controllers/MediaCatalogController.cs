using Microsoft.AspNetCore.Mvc;
using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Interfaces;

namespace NetflixWatchLists.Api.Controllers;

[ApiController]
[Route("api/media")]
public sealed class MediaCatalogController(IMediaCatalogService mediaCatalogService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<MediaItemSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<MediaItemSummaryDto>>> Search(
        [FromQuery] CatalogSearchCriteria criteria,
        CancellationToken cancellationToken) =>
        Ok(await mediaCatalogService.SearchAsync(criteria, cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<MediaItemDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MediaItemDetailsDto>> GetById(
        int id,
        CancellationToken cancellationToken) =>
        Ok(await mediaCatalogService.GetByIdAsync(id, cancellationToken));
}
