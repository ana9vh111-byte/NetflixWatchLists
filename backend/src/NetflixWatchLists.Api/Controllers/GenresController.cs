using Microsoft.AspNetCore.Mvc;
using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Interfaces;

namespace NetflixWatchLists.Api.Controllers;

[ApiController]
[Route("api/genres")]
public sealed class GenresController(IMediaCatalogService mediaCatalogService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<GenreDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GenreDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await mediaCatalogService.GetGenresAsync(cancellationToken));
}
