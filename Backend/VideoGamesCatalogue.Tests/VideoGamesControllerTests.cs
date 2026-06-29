using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MockQueryable.Moq;
using Moq;
using VideoGamesCatalogue.API.Controllers;
using VideoGamesCatalogue.API.Data;
using VideoGamesCatalogue.API.Models;

namespace VideoGamesCatalogue.Tests;

public class VideoGamesControllerTests
{
    private readonly Mock<ILogger<VideoGamesController>> _mockLogger;

    public VideoGamesControllerTests()
    {
        _mockLogger = new Mock<ILogger<VideoGamesController>>();
    }

    [Fact]
    public async Task GetVideoGames_ReturnsAllVideoGames()
    {
        // Arrange
        var games = new List<VideoGame>
        {
            new VideoGame { Id = 1, Title = "Test Game 1", Genre = "Action", Description = "Test 1" },
            new VideoGame { Id = 2, Title = "Test Game 2", Genre = "RPG", Description = "Test 2" }
        };

        var mockSet = games.BuildMockDbSet();
        var mockContext = new Mock<VideoGameContext>();
        mockContext.Setup(c => c.VideoGames).Returns(mockSet.Object);

        var controller = new VideoGamesController(mockContext.Object, _mockLogger.Object);

        // Act
        var result = await controller.GetVideoGames();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<VideoGame>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedGames = Assert.IsAssignableFrom<IEnumerable<VideoGame>>(okResult.Value);
        Assert.Equal(2, returnedGames.Count());
    }

    [Fact]
    public async Task GetVideoGame_ReturnsVideoGameById()
    {
        // Arrange
        var games = new List<VideoGame>
        {
            new VideoGame { Id = 1, Title = "Test Game", Genre = "Action", Description = "Test" },
            new VideoGame { Id = 2, Title = "Other Game", Genre = "RPG", Description = "Other" }
        };

        var mockSet = games.BuildMockDbSet();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>()))
            .ReturnsAsync((object[] ids) => games.FirstOrDefault(g => g.Id == (int)ids[0]));

        var mockContext = new Mock<VideoGameContext>();
        mockContext.Setup(c => c.VideoGames).Returns(mockSet.Object);

        var controller = new VideoGamesController(mockContext.Object, _mockLogger.Object);

        // Act
        var result = await controller.GetVideoGame(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<VideoGame>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedGame = Assert.IsType<VideoGame>(okResult.Value);
        Assert.Equal("Test Game", returnedGame.Title);
    }

    [Fact]
    public async Task GetVideoGame_ReturnsNotFound_WhenGameDoesNotExist()
    {
        // Arrange
        var games = new List<VideoGame>
        {
            new VideoGame { Id = 1, Title = "Test Game", Genre = "Action", Description = "Test" }
        };

        var mockSet = games.BuildMockDbSet();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>()))
            .ReturnsAsync((object[] ids) => games.FirstOrDefault(g => g.Id == (int)ids[0]));

        var mockContext = new Mock<VideoGameContext>();
        mockContext.Setup(c => c.VideoGames).Returns(mockSet.Object);

        var controller = new VideoGamesController(mockContext.Object, _mockLogger.Object);

        // Act
        var result = await controller.GetVideoGame(999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task CreateGame_CreatesNewVideoGame()
    {
        // Arrange
        var newGame = new VideoGame { Title = "New Game", Genre = "Action", Description = "New" };
        var games = new List<VideoGame>();

        var mockSet = games.BuildMockDbSet();
        var mockContext = new Mock<VideoGameContext>();
        mockContext.Setup(c => c.VideoGames).Returns(mockSet.Object);
        mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1)
            .Callback(() => newGame.Id = 1);

        var controller = new VideoGamesController(mockContext.Object, _mockLogger.Object);

        // Act
        var result = await controller.CreateGame(newGame);

        // Assert
        var actionResult = Assert.IsType<ActionResult<VideoGame>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedGame = Assert.IsType<VideoGame>(createdResult.Value);
        Assert.Equal("New Game", returnedGame.Title);

        // Verify behavior
        mockSet.Verify(m => m.Add(It.IsAny<VideoGame>()), Times.Once);
        mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteGame_RemovesVideoGame()
    {
        // Arrange
        var games = new List<VideoGame>
        {
            new VideoGame { Id = 1, Title = "Game to Delete", Genre = "Action", Description = "Test" }
        };

        var mockSet = games.BuildMockDbSet();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>()))
            .ReturnsAsync((object[] ids) => games.FirstOrDefault(g => g.Id == (int)ids[0]));

        var mockContext = new Mock<VideoGameContext>();
        mockContext.Setup(c => c.VideoGames).Returns(mockSet.Object);
        mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var controller = new VideoGamesController(mockContext.Object, _mockLogger.Object);

        // Act
        var result = await controller.DeleteGame(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
        mockSet.Verify(m => m.Remove(It.IsAny<VideoGame>()), Times.Once);
        mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteGame_ReturnsNotFound_WhenGameDoesNotExist()
    {
        // Arrange
        var games = new List<VideoGame>
        {
            new VideoGame { Id = 1, Title = "Test Game", Genre = "Action", Description = "Test" }
        };

        var mockSet = games.BuildMockDbSet();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>()))
            .ReturnsAsync((object[] ids) => games.FirstOrDefault(g => g.Id == (int)ids[0]));

        var mockContext = new Mock<VideoGameContext>();
        mockContext.Setup(c => c.VideoGames).Returns(mockSet.Object);

        var controller = new VideoGamesController(mockContext.Object, _mockLogger.Object);

        // Act
        var result = await controller.DeleteGame(999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
        mockSet.Verify(m => m.Remove(It.IsAny<VideoGame>()), Times.Never);
    }
}