using BookstoreApi.Controllers;
using BookstoreApi.DTOs;
using BookstoreApi.Models;
using BookstoreApi.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BookstoreApi.Tests
{
    public class LibrariesControllerTests
    {
        private readonly Mock<ILibraryService> _mockLibraryService;
        private readonly LibrariesController _controller;

        public LibrariesControllerTests()
        {
            _mockLibraryService = new Mock<ILibraryService>();
            _controller = new LibrariesController(_mockLibraryService.Object);
        }

        [Fact]
        public async Task GetAllLibraries_ReturnsOk_WithEmptyList()
        {
            _mockLibraryService.Setup(service => service.GetAllLibraries()).ReturnsAsync(new List<Library>());
            var result = await _controller.GetAllLibraries();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var libraries = Assert.IsAssignableFrom<IEnumerable<Library>>(okResult.Value);
            Assert.Empty(libraries);
        }

        [Fact]
        public async Task GetLibraryById_ReturnsNotFound_WhenLibraryDoesNotExist()
        {
            var nonExistentId = 9999;
            _mockLibraryService.Setup(service => service.GetLibraryById(nonExistentId)).ReturnsAsync((Library?)null);
            var result = await _controller.GetLibrary(nonExistentId);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreateLibrary_ReturnsCreated_WithValidData()
        {
            var libraryDto = new CreateLibraryDto { Name = "Central Library", Address = "456 Main St", City = "Springfield", Phone = "555-9876" };
            var createdLibrary = new Library { Id = 1, Name = libraryDto.Name, Address = libraryDto.Address, City = libraryDto.City, Phone = libraryDto.Phone };
            _mockLibraryService.Setup(service => service.CreateLibrary(It.IsAny<CreateLibraryDto>())).ReturnsAsync(createdLibrary);
            var result = await _controller.CreateLibrary(libraryDto);
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnedLibrary = Assert.IsType<Library>(createdResult.Value);
            Assert.Equal(libraryDto.Name, returnedLibrary.Name);
            Assert.Equal(libraryDto.Address, returnedLibrary.Address);
            Assert.True(returnedLibrary.Id > 0);
        }

        [Fact]
        public async Task CreateLibrary_ReturnsBadRequest_WhenNameIsMissing()
        {
            var libraryDto = new CreateLibraryDto { Name = "", Address = "456 Main St", City = "Springfield", Phone = "555-9876" };
            _controller.ModelState.AddModelError("Name", "Name is required");
            var result = await _controller.CreateLibrary(libraryDto);
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetLibraryById_ReturnsOk_WhenLibraryExists()
        {
            var existingLibrary = new Library { Id = 1, Name = "Test Library", Address = "789 Test Ave", City = "Test City", Phone = "555-1111" };
            _mockLibraryService.Setup(service => service.GetLibraryById(1)).ReturnsAsync(existingLibrary);
            var result = await _controller.GetLibrary(1);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var retrievedLibrary = Assert.IsType<Library>(okResult.Value);
            Assert.Equal(existingLibrary.Id, retrievedLibrary.Id);
            Assert.Equal(existingLibrary.Name, retrievedLibrary.Name);
        }

        [Fact]
        public async Task UpdateLibrary_ReturnsOk_WhenLibraryExists()
        {
            var updateDto = new UpdateLibraryDto { Name = "Updated Library", City = "Updated City" };
            var updatedLibrary = new Library { Id = 1, Name = "Updated Library", Address = "Original Address", City = "Updated City", Phone = "555-0000" };
            _mockLibraryService.Setup(service => service.UpdateLibrary(1, It.IsAny<UpdateLibraryDto>())).ReturnsAsync(updatedLibrary);
            var result = await _controller.UpdateLibrary(1, updateDto);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedLibrary = Assert.IsType<Library>(okResult.Value);
            Assert.Equal("Updated Library", returnedLibrary.Name);
            Assert.Equal("Updated City", returnedLibrary.City);
            Assert.Equal("Original Address", returnedLibrary.Address);
        }

        [Fact]
        public async Task UpdateLibrary_ReturnsNotFound_WhenLibraryDoesNotExist()
        {
            var updateDto = new UpdateLibraryDto { Name = "Updated Library" };
            _mockLibraryService.Setup(service => service.UpdateLibrary(9999, It.IsAny<UpdateLibraryDto>())).ReturnsAsync((Library?)null);
            var result = await _controller.UpdateLibrary(9999, updateDto);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteLibrary_ReturnsNoContent_WhenLibraryExists()
        {
            _mockLibraryService.Setup(service => service.DeleteLibrary(1)).ReturnsAsync(true);
            var result = await _controller.DeleteLibrary(1);
            Assert.IsType<NoContentResult>(result);
            _mockLibraryService.Verify(service => service.DeleteLibrary(1), Times.Once);
        }

        [Fact]
        public async Task DeleteLibrary_ReturnsNotFound_WhenLibraryDoesNotExist()
        {
            _mockLibraryService.Setup(service => service.DeleteLibrary(9999)).ReturnsAsync(false);
            var result = await _controller.DeleteLibrary(9999);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateLibrary_ReturnsBadRequest_WhenAddressIsMissing()
        {
            var libraryDto = new CreateLibraryDto { Name = "Test Library", Address = "", City = "Test City", Phone = "555-1234" };
            _controller.ModelState.AddModelError("Address", "Address is required");
            var result = await _controller.CreateLibrary(libraryDto);
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }
    }
}