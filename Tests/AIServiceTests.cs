using CampusTicketSystem.Data;
using CampusTicketSystem.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CampusTicketSystem.Tests
{
    public class AIServiceTests
    {
        [Fact]
        public async Task GetCategoryAndPrioritySuggestionAsync_ShouldReturnSuggestion()
        {
            // Arrange
            var httpClient = new HttpClient();
            var configuration = new Mock<IConfiguration>();
            configuration.Setup(c => c["OpenAI:ApiKey"]).Returns((string?)null);
            var logger = new Mock<ILogger<AIService>>();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new ApplicationDbContext(options);

            var aiService = new AIService(httpClient, configuration.Object, logger.Object, context);

            // Act
            var result = await aiService.GetCategoryAndPrioritySuggestionAsync("Yurt odasında Wi-Fi sürekli kopuyor, LMS'ye giremiyorum.");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.SuggestedDepartmentId > 0);
            Assert.NotEmpty(result.SuggestedDepartmentName);
        }

        [Fact]
        public async Task GetTicketSummaryAsync_ShouldReturnSummary()
        {
            // Arrange
            var httpClient = new HttpClient();
            var configuration = new Mock<IConfiguration>();
            configuration.Setup(c => c["OpenAI:ApiKey"]).Returns((string?)null);
            var logger = new Mock<ILogger<AIService>>();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new ApplicationDbContext(options);

            var aiService = new AIService(httpClient, configuration.Object, logger.Object, context);

            // Act
            var result = await aiService.GetTicketSummaryAsync("Test Title", "Test description for summary generation");

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }
    }
}

