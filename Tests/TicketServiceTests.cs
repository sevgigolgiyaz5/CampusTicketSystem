using CampusTicketSystem.Data;
using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;
using CampusTicketSystem.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CampusTicketSystem.Tests
{
    public class TicketServiceTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreateTicketAsync_ShouldCreateTicket()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var mapper = TestHelper.GetMapper();
            var notificationService = new Mock<INotificationService>();
            var logger = new Mock<ILogger<TicketService>>();
            var ticketService = new TicketService(context, mapper, notificationService.Object, logger.Object);

            var createDto = new CreateTicketDto
            {
                Description = "Test ticket description",
                DepartmentId = 1,
                Priority = TicketPriority.Medium,
                Title = "Test Ticket"
            };

            // Act
            var result = await ticketService.CreateTicketAsync(createDto, "test-user-id");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Ticket", result.Title);
            Assert.Equal("Test ticket description", result.Description);
            Assert.Equal(TicketPriority.Medium, result.Priority);
        }

        [Fact]
        public async Task GetTicketByIdAsync_ShouldReturnTicket()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var mapper = TestHelper.GetMapper();
            var notificationService = new Mock<INotificationService>();
            var logger = new Mock<ILogger<TicketService>>();
            var ticketService = new TicketService(context, mapper, notificationService.Object, logger.Object);

            var createDto = new CreateTicketDto
            {
                Description = "Test ticket",
                DepartmentId = 1,
                Priority = TicketPriority.High,
                Title = "Test"
            };

            var created = await ticketService.CreateTicketAsync(createDto, "test-user-id");

            // Act
            var result = await ticketService.GetTicketByIdAsync(created!.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(created.Id, result.Id);
            Assert.Equal("Test", result.Title);
        }
    }

    public static class TestHelper
    {
        public static AutoMapper.IMapper GetMapper()
        {
            var config = new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CampusTicketSystem.Mappings.MappingProfile>();
            });
            return config.CreateMapper();
        }
    }
}

