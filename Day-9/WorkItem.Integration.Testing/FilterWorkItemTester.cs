using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using TestApplication;

namespace WorkItem.Integration.Testing
{
    public class FilterWorkItemTester : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public FilterWorkItemTester(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("Pending")]
        [InlineData("InProgress")]
        [InlineData("Completed")]
        public async Task FilterByStatus_ValidStatus_ReturnsOk(string status)
        {
            // Act
            var response = await _client.GetAsync(
                $"/api/workitems/filter/status?status={status}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task FilterByStatus_NoMatchingItems_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync(
                "/api/workitems/filter/status?status=Completed");

            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            Assert.Equal("Work item not found.", content);
        }

        [Fact]
        public async Task FilterByPriority_ValidPriority_ReturnsOk()
        {
            // Act
            var response = await _client.GetAsync(
                "/api/workitems/filter/priority?priority=3");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task FilterByPriority_NoMatchingItems_ReturnsEmptyList()
        {
            // Act
            var response = await _client.GetAsync(
                "/api/workitems/filter/priority?priority=5");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var items = await response.Content
                .ReadFromJsonAsync<List<ItemManagement.Models.Domain.WorkItem>>();

            Assert.NotNull(items);
            Assert.Empty(items);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        [InlineData(-1)]
        [InlineData(100)]
        public async Task FilterByPriority_InvalidRange_ReturnsBadRequest(int priority)
        {
            // Act
            var response = await _client.GetAsync(
                $"/api/workitems/filter/priority?priority={priority}");

            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            Assert.Equal(
                "Priority must be between 1 and 5.",
                content);
        }

        [Fact]
        public async Task FilterByPriority_StringParameter_ReturnsBadRequest()
        {
            // Act
            var response = await _client.GetAsync(
                "/api/workitems/filter/priority?priority=abc");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

    }
}
