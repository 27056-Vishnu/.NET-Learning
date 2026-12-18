using ItemManagement.Models.Enums;
using ItemManagement.Repository;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net;
using TestApplication.Controllers;

namespace WorkItem.Unit.Testing
{
    public class FilterWorkItemTester
    {
        private readonly Mock<IWorkItemRepository> _mockRepository;
        private readonly WorkItemsController _controller;

        public FilterWorkItemTester()
        {
            _mockRepository = new Mock<IWorkItemRepository>();
            _controller = new WorkItemsController(_mockRepository.Object);
        }
        // Scenario 1: OK Response
        [Fact]
        public void ValidStatus_FilterByStatus_ReturnsOk()
        {
            // Arrange
            var items = new List<ItemManagement.Models.Domain.WorkItem>
    {
        new ItemManagement.Models.Domain.WorkItem { Status = WorkItemStatus.Pending }
    };

            _mockRepository
                .Setup(x => x.GetAll())
                .Returns(items);

            // Act
            var result = _controller.FilterByStatus(WorkItemStatus.Pending);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }


        // Scenario 2: No Items Found
        [Fact]
        public void NoMatchingStatus_FilterByStatus_ReturnsNotFoundMessage()
        {
            // Arrange
            _mockRepository
                .Setup(x => x.GetAll())
                .Returns(new List<ItemManagement.Models.Domain.WorkItem>());

            // Act
            var result = _controller.FilterByStatus(WorkItemStatus.Pending);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal("Work item not found.", notFoundResult.Value);
        }

        // Scenario 1: OK Response
        [Fact]
        public void ValidPriority_FilterByPriority_ReturnsOk()
        {
            // Arrange
            var items = new List<ItemManagement.Models.Domain.WorkItem>
    {
        new ItemManagement.Models.Domain.WorkItem { Priority = 3 }
    };

            _mockRepository
                .Setup(x => x.GetAll())
                .Returns(items);

            // Act
            var result = _controller.FilterByPriority(3);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }


        // Scenario 2: Priority Outside Valid Range
        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        [InlineData(-1)]
        public void InvalidPriority_FilterByPriority_ReturnsBadRequest(int priority)
        {
            // Act
            var result = _controller.FilterByPriority(priority);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(
                "Priority must be between 1 and 5.",
                badRequestResult.Value
            );
        }
    }
}
