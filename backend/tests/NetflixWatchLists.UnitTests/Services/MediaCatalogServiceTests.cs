using Moq;
using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Exceptions;
using NetflixWatchLists.Application.Interfaces;
using NetflixWatchLists.Application.Services;
using NetflixWatchLists.Domain.Entities;
using NetflixWatchLists.Domain.Enums;
using Xunit;

namespace NetflixWatchLists.UnitTests.Services;

public sealed class MediaCatalogServiceTests
{
    private readonly Mock<IMediaCatalogRepository> _repository = new();
    private readonly MediaCatalogService _service;

    public MediaCatalogServiceTests()
    {
        _service = new MediaCatalogService(_repository.Object);
    }

    [Fact]
    public async Task SearchAsync_TrimsTitleAndPassesAllFiltersToRepository()
    {
        var criteria = new CatalogSearchCriteria("  dark ", MediaType.Series, GenreId: 4, ReleaseYear: 2017);
        _repository
            .Setup(repository => repository.SearchAsync(
                It.Is<CatalogSearchCriteria>(value =>
                    value.Title == "dark"
                    && value.Type == MediaType.Series
                    && value.GenreId == 4
                    && value.ReleaseYear == 2017),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<MediaItem>());

        var result = await _service.SearchAsync(criteria);

        Assert.Empty(result);
        _repository.VerifyAll();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public async Task SearchAsync_Throws_WhenGenreIdIsInvalid(int genreId)
    {
        await Assert.ThrowsAsync<ApplicationValidationException>(() =>
            _service.SearchAsync(new CatalogSearchCriteria(GenreId: genreId)));
    }

    [Fact]
    public async Task GetByIdAsync_Throws_WhenItemDoesNotExist()
    {
        _repository
            .Setup(repository => repository.GetByIdAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync((MediaItem?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(42));
    }
}
