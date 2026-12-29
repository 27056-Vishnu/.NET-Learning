using ItemManagement.Models.DTOs;
using ItemManagement.Models.Enums;
using ItemManagement.Repository;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TestApplication.Controllers;

namespace WorkItem.Unit.Testing
{
    public class UpdateWorkItemTester
    {

        private readonly Mock<IWorkItemRepository> _mockRepository;
        private readonly WorkItemsController _controller;

        public UpdateWorkItemTester()
        {
            _mockRepository = new Mock<IWorkItemRepository>();
            _controller = new WorkItemsController(_mockRepository.Object);
        }

        // Scenario 1: Valid status transition returns OK
        [Theory]
        [InlineData(WorkItemStatus.Pending, WorkItemStatus.InProgress)]
        [InlineData(WorkItemStatus.InProgress, WorkItemStatus.Completed)]
        public void ValidTransition_ChangeStatus_ReturnsOk(
            WorkItemStatus currentStatus,
            WorkItemStatus newStatus)
        {
            // Arrange
            int id = 1;

            var item = new ItemManagement.Models.Domain.WorkItem
            {
                Id = id,
                Status = currentStatus
            };

            var dto = new UpdateStatusDto
            {
                Status = newStatus
            };

            _mockRepository
                .Setup(x => x.GetById(id))
                .Returns(item);

            // Act
            var result = _controller.ChangeStatus(id, dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var updatedItem = Assert.IsType<ItemManagement.Models.Domain.WorkItem>(okResult.Value);

            Assert.Equal(newStatus, updatedItem.Status);
        }


        // Scenario 2: Work item not found
        [Fact]
        public void InvalidId_ChangeStatus_ReturnsNotFound()
        {
            // Arrange
            int id = 999;

            var dto = new UpdateStatusDto
            {
                Status = WorkItemStatus.InProgress
            };

            _mockRepository
                .Setup(x => x.GetById(id))
                .Returns((ItemManagement.Models.Domain.WorkItem)null!);

            // Act
            var result = _controller.ChangeStatus(id, dto);

            // Assert
            var notFoundResult =
                Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal("Work item not found.", notFoundResult.Value);
        }


        // Scenario 3: Invalid status transitions
        [Theory]
        [InlineData(WorkItemStatus.Pending, WorkItemStatus.Completed)]
        [InlineData(WorkItemStatus.Completed, WorkItemStatus.InProgress)]
        [InlineData(WorkItemStatus.InProgress, WorkItemStatus.Pending)]
        [InlineData(WorkItemStatus.Completed, WorkItemStatus.Pending)]
        public void InvalidTransition_ChangeStatus_ReturnsBadRequest(
            WorkItemStatus currentStatus,
            WorkItemStatus newStatus)
        {
            // Arrange
            int id = 1;

            var item = new ItemManagement.Models.Domain.WorkItem
            {
                Id = id,
                Status = currentStatus
            };

            var dto = new UpdateStatusDto
            {
                Status = newStatus
            };

            _mockRepository
                .Setup(x => x.GetById(id))
                .Returns(item);

            // Act
            var result = _controller.ChangeStatus(id, dto);

            // Assert
            var badRequestResult =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(
                "Invalid status transition.",
                badRequestResult.Value
            );
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void EmptyTitle_UpdateWorkItem_ReturnsBadRequest(string? title)
        {
            // Arrange
            var dto = new UpdateWorkItemDto
            {
                Title = title!,
                Description = "Test description",
                Priority = 3,
                DueDate = DateTime.Today.AddDays(2)
            };

            // Act
            var result = _controller.UpdateWorkItem(1, dto);

            // Assert
            var badRequestResult =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(
                "Title cannot be empty.",
                badRequestResult.Value
            );
        }

        [Fact]
        public void PastDueDate_UpdateWorkItem_ReturnsBadRequest()
        {
            // Arrange
            var dto = new UpdateWorkItemDto
            {
                Title = "Task 1",
                Description = "Test description",
                Priority = 3,
                DueDate = DateTime.Today.AddDays(-1)
            };

            // Act
            var result = _controller.UpdateWorkItem(1, dto);

            // Assert
            var badRequestResult =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(
                "Due date cannot be in the past.",
                badRequestResult.Value
            );
        }

        [Fact]
        public void EmptyDescription_UpdateWorkItem_ReturnsOk()
        {
            // Arrange
            int id = 1;

            var item = new ItemManagement.Models.Domain.WorkItem
            {
                Id = id,
                Title = "Old Task"
            };

            var dto = new UpdateWorkItemDto
            {
                Title = "Updated Task",
                Description = "",
                Priority = 3,
                DueDate = DateTime.Today.AddDays(2)
            };

            _mockRepository
                .Setup(x => x.GetById(id))
                .Returns(item);

            // Act
            var result = _controller.UpdateWorkItem(id, dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var updatedItem = Assert.IsType<ItemManagement.Models.Domain.WorkItem>(okResult.Value);

            Assert.Equal("", updatedItem.Description);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        [InlineData(-1)]
        public void InvalidPriority_UpdateWorkItem_ReturnsBadRequest(int priority)
        {
            // Arrange
            var dto = new UpdateWorkItemDto
            {
                Title = "Task 1",
                Description = "Test description",
                Priority = priority,
                DueDate = DateTime.Today.AddDays(2)
            };

            // Act
            var result = _controller.UpdateWorkItem(1, dto);

            // Assert
            var badRequestResult =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(
                "Priority must be between 1 and 5.",
                badRequestResult.Value
            );
        }

        [Fact]
        public void InvalidId_UpdateWorkItem_ReturnsNotFound()
        {
            // Arrange
            int id = 999;

            var dto = new UpdateWorkItemDto
            {
                Title = "Task 1",
                Description = "Test description",
                Priority = 3,
                DueDate = DateTime.Today.AddDays(2)
            };

            _mockRepository
                .Setup(x => x.GetById(id))
                .Returns((ItemManagement.Models.Domain.WorkItem)null!);

            // Act
            var result = _controller.UpdateWorkItem(id, dto);

            // Assert
            var notFoundResult =
                Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal(
                "Work item not found.",
                notFoundResult.Value
            );
        }

        [Fact]
        public void ValidWorkItem_UpdateWorkItem_ReturnsOk()
        {
            // Arrange
            int id = 1;

            var item = new ItemManagement.Models.Domain.WorkItem
            {
                Id = id,
                Title = "Old Task",
                Priority = 2
            };

            var dto = new UpdateWorkItemDto
            {
                Title = "Updated Task",
                Description = "Updated description",
                Priority = 5,
                DueDate = DateTime.Today.AddDays(3)
            };

            _mockRepository
                .Setup(x => x.GetById(id))
                .Returns(item);

            // Act
            var result = _controller.UpdateWorkItem(id, dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var updatedItem = Assert.IsType<ItemManagement.Models.Domain.WorkItem>(okResult.Value);

            Assert.Equal("Updated Task", updatedItem.Title);
            Assert.Equal("Updated description", updatedItem.Description);
            Assert.Equal(5, updatedItem.Priority);
            Assert.Equal(dto.DueDate, updatedItem.DueDate);

            _mockRepository.Verify(
                x => x.Update(It.IsAny<ItemManagement.Models.Domain.WorkItem>()),
                Times.Once
            );
        }

    }
}
