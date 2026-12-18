using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using TestApplication;

namespace WorkItem.Integration.Testing
{


    public class WorkItemTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public WorkItemTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAllWorkItems_ValidRequest_ReturnsOk()
        {
            // Arrange
            var url = "/api/workitems";

            // Act
            var response = await _client.GetAsync(url);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetWorkItemById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidId = -1;

            // Act
            var response = await _client.GetAsync(
                $"/api/workitems/{invalidId}");

            // Assert
            Assert.Equal(
                HttpStatusCode.NotFound,
                response.StatusCode);
        }

        [Fact]
        public async Task GetWorkItemById_InvalidId_ReturnsErrorMessage()
        {
            // Arrange
            int invalidId = -1;

            // Act
            var response = await _client.GetAsync(
                $"/api/workitems/{invalidId}");

            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            Assert.Equal("Work item not found.", content);
        }

        [Fact]
        public async Task GetWorkItemById_StringId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync(
                "/api/workitems/abc");

            // Assert
            Assert.Equal(
                HttpStatusCode.NotFound,
                response.StatusCode);
        }
    }

}
