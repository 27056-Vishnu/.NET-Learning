using ItemManagement.Repository;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using TestApplication.Controllers;

namespace WorkItem.Unit.Testing
{
    public class DeleteWorkItemTester
    {
        private readonly Mock<IWorkItemRepository> _mockRepository;
        private readonly WorkItemsController _controller;

        public DeleteWorkItemTester()
        {
            _mockRepository = new Mock<IWorkItemRepository>();
            _controller = new WorkItemsController(_mockRepository.Object);
        }

        [Fact]
        public void InvalidId_DeleteWorkItem_ReturnsNotFound()
        {
            // Arrange
            int id = 999;

            _mockRepository
                .Setup(x => x.Delete(id))
                .Returns(false);

            // Act
            var result = _controller.DeleteWorkItem(id);

            // Assert
            var notFoundResult =
                Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal("Work item not found.", notFoundResult.Value);
        }

        [Fact]
        public void ValidId_DeleteWorkItem_ReturnsNoContent()
        {
            // Arrange
            int id = 1;

            _mockRepository
                .Setup(x => x.Delete(id))
                .Returns(true);

            // Act
            var result = _controller.DeleteWorkItem(id);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }
    }
}
