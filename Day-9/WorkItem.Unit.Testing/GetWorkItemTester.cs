using ItemManagement.Models.Domain;
using ItemManagement.Repository;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net;
using TestApplication.Controllers;

namespace WorkItem.Unit.Testing
{
    public class GetWorkItemTester
    {
        private readonly Mock<IWorkItemRepository> _mockRepository;
        private readonly WorkItemsController _controller;

        public GetWorkItemTester()
        {
            _mockRepository = new Mock<IWorkItemRepository>();
            _controller = new WorkItemsController(_mockRepository.Object);
        }

        [Fact]
        public void WorkItemsExist_GetAllWorkItems_ReturnsOk()
        {
            // Arrange
            var items = new List<ItemManagement.Models.Domain.WorkItem>
        {
            new ItemManagement.Models.Domain.WorkItem { Title = "Task 1" },
            new ItemManagement.Models.Domain.WorkItem { Title = "Task 2" }
        };

            _mockRepository
                .Setup(repo => repo.GetAll())
                .Returns(items);

            // Act
            var result = _controller.GetAllWorkItems();

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void WorkItemsExist_GetAllWorkItems_ReturnsCorrectItems()
        {
            // Arrange
            var items = new List<ItemManagement.Models.Domain.WorkItem>
        {
            new ItemManagement.Models.Domain.WorkItem { Title = "Task 1" },
            new ItemManagement.Models.Domain.WorkItem { Title = "Task 2" }
        };

            _mockRepository
                .Setup(repo => repo.GetAll())
                .Returns(items);

            // Act
            var result = _controller.GetAllWorkItems();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedItems =
                Assert.IsAssignableFrom<IEnumerable<ItemManagement.Models.Domain.WorkItem>>(okResult.Value);

            Assert.Equal(2, returnedItems.Count());
            Assert.Equal("Task 1", returnedItems.First().Title);
            Assert.Equal("Task 2", returnedItems.Last().Title);
        }

        [Fact]
        public void NoWorkItems_GetAllWorkItems_ReturnsEmptyList()
        {
            // Arrange
            _mockRepository
                .Setup(repo => repo.GetAll())
                .Returns(new List<ItemManagement.Models.Domain.WorkItem>());

            // Act
            var result = _controller.GetAllWorkItems();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedItems =
                Assert.IsAssignableFrom<IEnumerable<ItemManagement.Models.Domain.WorkItem>>(okResult.Value);

            Assert.Empty(returnedItems);
        }

        [Fact]
        public void ValidId_GetWorkItemById_ReturnsOk()
        {
            // Arrange
            int id = 1;

            var workItem = new ItemManagement.Models.Domain.WorkItem
            {
                Id = 1,
                Title = "Task 1"
            };

            _mockRepository
                .Setup(repo => repo.GetById(id))
                .Returns(workItem);

            // Act
            var result = _controller.GetWorkItemById(id);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void InvalidId_GetWorkItemById_ReturnsNotFoundMessage()
        {
            // Arrange
            int id = 999;

            _mockRepository
                .Setup(repo => repo.GetById(id))
                .Returns((ItemManagement.Models.Domain.WorkItem)null!);

            // Act
            var result = _controller.GetWorkItemById(id);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal("Work item not found.", notFoundResult.Value);
        }
    }
}
