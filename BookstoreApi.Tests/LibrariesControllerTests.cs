using System.Net;
using System.Net.Http.Json;
using BookstoreApi.DTOs;
using BookstoreApi.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BookstoreApi.Tests
{
    public class LibrariesControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public LibrariesControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAllLibraries_ReturnsOk_WithEmptyList()
        {
            // Act
            var response = await _client.GetAsync("/api/libraries");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var libraries = await response.Content.ReadFromJsonAsync<List<Library>>();
            Assert.NotNull(libraries);
        }

        [Fact]
        public async Task GetLibraryById_ReturnsNotFound_WhenLibraryDoesNotExist()
        {
            // Arrange
            var nonExistentId = 9999;

            // Act
            var response = await _client.GetAsync($"/api/libraries/{nonExistentId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateLibrary_ReturnsCreated_WithValidData()
        {
            // Arrange
            var libraryDto = new CreateLibraryDto
            {
                Name = "Central Library",
                Address = "456 Main St",
                City = "Springfield",
                Phone = "555-9876"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/libraries", libraryDto);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var createdLibrary = await response.Content.ReadFromJsonAsync<Library>();
            Assert.NotNull(createdLibrary);
            Assert.Equal(libraryDto.Name, createdLibrary.Name);
            Assert.Equal(libraryDto.Address, createdLibrary.Address);
            Assert.True(createdLibrary.Id > 0);
        }

        [Fact]
        public async Task CreateLibrary_ReturnsBadRequest_WhenNameIsMissing()
        {
            // Arrange
            var libraryDto = new
            {
                Name = "", // Empty name
                Address = "456 Main St",
                City = "Springfield",
                Phone = "555-9876"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/libraries", libraryDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetLibraryById_ReturnsOk_WhenLibraryExists()
        {
            // Arrange - Crear librería
            var libraryDto = new CreateLibraryDto
            {
                Name = "Test Library",
                Address = "789 Test Ave",
                City = "Test City",
                Phone = "555-1111"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/libraries", libraryDto);
            var createdLibrary = await createResponse.Content.ReadFromJsonAsync<Library>();

            // Act
            var response = await _client.GetAsync($"/api/libraries/{createdLibrary!.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var retrievedLibrary = await response.Content.ReadFromJsonAsync<Library>();
            Assert.NotNull(retrievedLibrary);
            Assert.Equal(createdLibrary.Id, retrievedLibrary.Id);
            Assert.Equal(libraryDto.Name, retrievedLibrary.Name);
        }

        [Fact]
        public async Task UpdateLibrary_ReturnsOk_WhenLibraryExists()
        {
            // Arrange - Crear librería
            var libraryDto = new CreateLibraryDto
            {
                Name = "Original Library",
                Address = "Original Address",
                City = "Original City",
                Phone = "555-0000"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/libraries", libraryDto);
            var createdLibrary = await createResponse.Content.ReadFromJsonAsync<Library>();

            var updateDto = new UpdateLibraryDto
            {
                Name = "Updated Library",
                City = "Updated City"
            };

            // Act
            var response = await _client.PutAsJsonAsync($"/api/libraries/{createdLibrary!.Id}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var updatedLibrary = await response.Content.ReadFromJsonAsync<Library>();
            Assert.NotNull(updatedLibrary);
            Assert.Equal("Updated Library", updatedLibrary.Name);
            Assert.Equal("Updated City", updatedLibrary.City);
            Assert.Equal("Original Address", updatedLibrary.Address); // Unchanged field
        }

        [Fact]
        public async Task UpdateLibrary_ReturnsNotFound_WhenLibraryDoesNotExist()
        {
            // Arrange
            var updateDto = new UpdateLibraryDto
            {
                Name = "Updated Library"
            };

            // Act
            var response = await _client.PutAsJsonAsync("/api/libraries/9999", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteLibrary_ReturnsNoContent_WhenLibraryExists()
        {
            // Arrange - Crear librería
            var libraryDto = new CreateLibraryDto
            {
                Name = "Library to Delete",
                Address = "Delete Address",
                City = "Delete City",
                Phone = "555-3333"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/libraries", libraryDto);
            var createdLibrary = await createResponse.Content.ReadFromJsonAsync<Library>();

            // Act
            var response = await _client.DeleteAsync($"/api/libraries/{createdLibrary!.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            // Verify deletion
            var getResponse = await _client.GetAsync($"/api/libraries/{createdLibrary.Id}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteLibrary_ReturnsNotFound_WhenLibraryDoesNotExist()
        {
            // Act
            var response = await _client.DeleteAsync("/api/libraries/9999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateLibrary_ReturnsBadRequest_WhenAddressIsMissing()
        {
            // Arrange
            var libraryDto = new
            {
                Name = "Test Library",
                Address = "", // Empty address
                City = "Test City",
                Phone = "555-1234"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/libraries", libraryDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
