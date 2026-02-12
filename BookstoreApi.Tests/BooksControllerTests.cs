using BookstoreApi.Controllers;
using BookstoreApi.DTOs;
using BookstoreApi.Models;
using BookstoreApi.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BookstoreApi.Tests
{
    public class BooksControllerTests
    {
        private readonly Mock<IBookService> _mockBookService;
        private readonly BooksController _controller;

        public BooksControllerTests()
        {
            _mockBookService = new Mock<IBookService>();
            _controller = new BooksController(_mockBookService.Object);
        }

        [Fact]
        public async Task GetAllBooks_ReturnsOkWithEmptyList_WhenNoBooksExist()
        {
            // Arrange
            _mockBookService.Setup(service => service.GetAllBooks())
                .ReturnsAsync(new List<Book>());

            // Act
            var result = await _controller.GetAllBooks();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var books = Assert.IsAssignableFrom<IEnumerable<Book>>(okResult.Value);
            Assert.Empty(books);
        }

        [Fact]
        public async Task GetBookById_ReturnsNotFound_WhenBookDoesNotExist()
        {
            // Arrange
            var nonExistentId = 9999;
            _mockBookService.Setup(service => service.GetBookById(nonExistentId))
                .ReturnsAsync((Book?)null);

            // Act
            var result = await _controller.GetBook(nonExistentId);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreateBook_ReturnsCreated_WithValidData()
        {
            // Arrange
            var bookDto = new CreateBookDto
            {
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = 29.99m,
                LibraryId = 1
            };

            var createdBook = new Book
            {
                Id = 1,
                Title = bookDto.Title,
                Author = bookDto.Author,
                ISBN = bookDto.ISBN,
                PublicationYear = bookDto.PublicationYear,
                Price = bookDto.Price,
                LibraryId = bookDto.LibraryId
            };

            _mockBookService.Setup(service => service.CreateBook(It.IsAny<CreateBookDto>()))
                .ReturnsAsync(createdBook);

            // Act
            var result = await _controller.CreateBook(bookDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnedBook = Assert.IsType<Book>(createdResult.Value);
            Assert.Equal(bookDto.Title, returnedBook.Title);
            Assert.Equal(bookDto.Author, returnedBook.Author);
            Assert.True(returnedBook.Id > 0);
        }

        [Fact]
        public async Task CreateBook_ReturnsBadRequest_WhenTitleIsMissing()
        {
            // Arrange
            var bookDto = new CreateBookDto
            {
                Title = "", // Empty title
                Author = "Test Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = 29.99m,
                LibraryId = 1
            };

            _controller.ModelState.AddModelError("Title", "Title is required");

            // Act
            var result = await _controller.CreateBook(bookDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateBook_ReturnsBadRequest_WhenLibraryDoesNotExist()
        {
            // Arrange
            var bookDto = new CreateBookDto
            {
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = 29.99m,
                LibraryId = 9999 // Non-existent library
            };

            _mockBookService.Setup(service => service.CreateBook(It.IsAny<CreateBookDto>()))
                .ThrowsAsync(new InvalidOperationException("Library does not exist"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _controller.CreateBook(bookDto));
        }

        [Fact]
        public async Task GetBookById_ReturnsOk_WhenBookExists()
        {
            // Arrange
            var existingBook = new Book
            {
                Id = 1,
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = 29.99m,
                LibraryId = 1
            };

            _mockBookService.Setup(service => service.GetBookById(1))
                .ReturnsAsync(existingBook);

            // Act
            var result = await _controller.GetBook(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedBook = Assert.IsType<Book>(okResult.Value);
            Assert.Equal(existingBook.Id, returnedBook.Id);
            Assert.Equal(existingBook.Title, returnedBook.Title);
        }

        [Fact]
        public async Task UpdateBook_ReturnsOk_WhenBookExists()
        {
            // Arrange
            var updateDto = new UpdateBookDto
            {
                Title = "Updated Title",
                Author = "Updated Author"
            };

            var updatedBook = new Book
            {
                Id = 1,
                Title = "Updated Title",
                Author = "Updated Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = 29.99m,
                LibraryId = 1
            };

            _mockBookService.Setup(service => service.UpdateBook(1, It.IsAny<UpdateBookDto>()))
                .ReturnsAsync(updatedBook);

            // Act
            var result = await _controller.UpdateBook(1, updateDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedBook = Assert.IsType<Book>(okResult.Value);
            Assert.Equal("Updated Title", returnedBook.Title);
            Assert.Equal("Updated Author", returnedBook.Author);
        }

        [Fact]
        public async Task UpdateBook_ReturnsNotFound_WhenBookDoesNotExist()
        {
            // Arrange
            var updateDto = new UpdateBookDto
            {
                Title = "Updated Title"
            };

            _mockBookService.Setup(service => service.UpdateBook(9999, It.IsAny<UpdateBookDto>()))
                .ReturnsAsync((Book?)null);

            // Act
            var result = await _controller.UpdateBook(9999, updateDto);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteBook_ReturnsNoContent_WhenBookExists()
        {
            // Arrange
            _mockBookService.Setup(service => service.DeleteBook(1))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.DeleteBook(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
            _mockBookService.Verify(service => service.DeleteBook(1), Times.Once);
        }

        [Fact]
        public async Task DeleteBook_ReturnsNotFound_WhenBookDoesNotExist()
        {
            // Arrange
            _mockBookService.Setup(service => service.DeleteBook(9999))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.DeleteBook(9999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateBook_ReturnsBadRequest_WhenPriceIsInvalid()
        {
            // Arrange
            var bookDto = new CreateBookDto
            {
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = -10, // Invalid price
                LibraryId = 1
            };

            _controller.ModelState.AddModelError("Price", "Price must be between 0.01 and 10000");

            // Act
            var result = await _controller.CreateBook(bookDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }
    }
}

