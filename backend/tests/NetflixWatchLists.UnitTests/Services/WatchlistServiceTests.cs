using Moq;
using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Exceptions;
using NetflixWatchLists.Application.Interfaces;
using NetflixWatchLists.Application.Services;
using NetflixWatchLists.Domain.Entities;
using Xunit;

namespace NetflixWatchLists.UnitTests.Services;

public sealed class WatchlistServiceTests
{
    private readonly Mock<IWatchlistRepository> _watchlistRepository = new();
    private readonly Mock<IMediaCatalogRepository> _mediaCatalogRepository = new();
    private readonly WatchlistService _service;

    public WatchlistServiceTests()
    {
        _service = new WatchlistService(_watchlistRepository.Object, _mediaCatalogRepository.Object);
    }

    [Fact]
    public async Task CreateAsync_TrimsNameAndAssociatesListWithUser()
    {
        _watchlistRepository
            .Setup(repository => repository.GetByNameForUserAsync(
                7,
                "Sci-Fi",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Watchlist?)null);
        _watchlistRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Watchlist>(), It.IsAny<CancellationToken>()))
            .Callback<Watchlist, CancellationToken>((watchlist, _) => watchlist.Id = 12)
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(7, new CreateWatchlistRequest("  Sci-Fi  "));

        Assert.Equal(12, result.Id);
        Assert.Equal("Sci-Fi", result.Name);
        _watchlistRepository.Verify(repository => repository.AddAsync(
            It.Is<Watchlist>(watchlist => watchlist.UserId == 7 && watchlist.Name == "Sci-Fi"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddMediaItemAsync_Throws_WhenWatchlistDoesNotBelongToUser()
    {
        _watchlistRepository
            .Setup(repository => repository.GetByIdForUserAsync(7, 12, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Watchlist?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.AddMediaItemAsync(7, 12, 3));
        _mediaCatalogRepository.VerifyNoOtherCalls();
        _watchlistRepository.Verify(repository => repository.AddItemAsync(
            It.IsAny<WatchlistItem>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddMediaItemAsync_ThrowsConflict_WhenItemIsAlreadyInWatchlist()
    {
        var watchlist = new Watchlist
        {
            Id = 12,
            UserId = 7,
            Items = [new WatchlistItem { WatchlistId = 12, MediaItemId = 3 }]
        };
        _watchlistRepository
            .Setup(repository => repository.GetByIdForUserAsync(7, 12, It.IsAny<CancellationToken>()))
            .ReturnsAsync(watchlist);

        await Assert.ThrowsAsync<ConflictException>(() => _service.AddMediaItemAsync(7, 12, 3));
        _mediaCatalogRepository.VerifyNoOtherCalls();
        _watchlistRepository.Verify(repository => repository.AddItemAsync(
            It.IsAny<WatchlistItem>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddMediaItemAsync_AddsItem_WhenWatchlistAndMediaExist()
    {
        var watchlist = new Watchlist { Id = 12, UserId = 7 };
        _watchlistRepository
            .Setup(repository => repository.GetByIdForUserAsync(7, 12, It.IsAny<CancellationToken>()))
            .ReturnsAsync(watchlist);
        _mediaCatalogRepository
            .Setup(repository => repository.GetByIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MediaItem { Id = 3, Title = "Dark" });

        await _service.AddMediaItemAsync(7, 12, 3);

        _watchlistRepository.Verify(repository => repository.AddItemAsync(
            It.Is<WatchlistItem>(item => item.WatchlistId == 12 && item.MediaItemId == 3),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RemoveMediaItemAsync_ThrowsNotFound_WhenItemIsNotInWatchlist()
    {
        _watchlistRepository
            .Setup(repository => repository.GetByIdForUserAsync(7, 12, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Watchlist { Id = 12, UserId = 7 });

        await Assert.ThrowsAsync<NotFoundException>(() => _service.RemoveMediaItemAsync(7, 12, 3));
        _watchlistRepository.Verify(repository => repository.RemoveItemAsync(
            12,
            3,
            It.IsAny<CancellationToken>()), Times.Never);
    }
}
