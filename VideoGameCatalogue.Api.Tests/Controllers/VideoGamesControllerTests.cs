using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using VideoGameCatalogue.Api.Controllers;
using VideoGameCatalogue.Api.Data;
using VideoGameCatalogue.Api.Models;
using Xunit;

namespace VideoGameCatalogue.Api.Tests.Controllers
{
    public class VideoGamesControllerTests
    {
        private VideoGamesDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<VideoGamesDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new VideoGamesDbContext(options);
        }

        [Fact]
        public async Task GetVideoGames_ReturnsAllGames()
        {
            // Arrange
            var context = GetDbContext();
            context.VideoGames.Add(new VideoGame { Title = "Halo", Platform = "Xbox", Genre="Action", ReleaseDate = new DateTime() });
            context.VideoGames.Add(new VideoGame { Title = "Zelda", Platform = "Switch", Genre = "Action", ReleaseDate = new DateTime() });
            await context.SaveChangesAsync();

            var controller = new VideoGamesController(context);

            // Act
            var result = await controller.GetVideoGames();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<VideoGame>>>(result);
            Assert.Equal(2, actionResult.Value.Count());
        }

        [Fact]
        public async Task PostVideoGame_CreatesGame()
        {
            // Arrange
            var context = GetDbContext();
            var controller = new VideoGamesController(context);

            var game = new VideoGame
            {
                Title = "God of War",
                Platform = "PlayStation",
                Genre ="Action",
                ReleaseDate = new DateTime()
            };

            // Act
            await controller.PostVideoGame(game);

            // Assert
            Assert.Equal(1, context.VideoGames.Count());
        }

        [Fact]
        public async Task DeleteVideoGame_RemovesGame()
        {
            // Arrange
            var context = GetDbContext();
            var game = new VideoGame { Title = "Halo", Platform = "Xbox" , Genre = "Action", ReleaseDate = new DateTime()};
            context.VideoGames.Add(game);
            await context.SaveChangesAsync();

            var controller = new VideoGamesController(context);

            // Act
            await controller.DeleteVideoGame(game.Id);

            // Assert
            Assert.Empty(context.VideoGames);
        }

    }
}
