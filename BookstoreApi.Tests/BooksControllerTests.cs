using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using BookstoreApi.DTOs;
using BookstoreApi.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BookstoreApi.Tests
{
    public class BooksControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public BooksControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAllBooks_ReturnsOkWithEmptyList_WhenNoBooksExist()
        {
            // Act
            var response = await _client.GetAsync("/api/books");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var books = await response.Content.ReadFromJsonAsync<List<Book>>();
            Assert.NotNull(books);
        }

        [Fact]
        public async Task GetBookById_ReturnsNotFound_WhenBookDoesNotExist()
        {
            // Arrange
            var nonExistentId = 9999;

            // Act
            var response = await _client.GetAsync($"/api/books/{nonExistentId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateBook_ReturnsCreated_WithValidData()
        {
            // Arrange - Primero crear una librería
            var libraryDto = new CreateLibraryDto
            {
                Name = "Test Library",
                Address = "123 Test St",
                City = "Test City",
                Phone = "555-1234"
            };
            var libraryResponse = await _client.PostAsJsonAsync("/api/libraries", libraryDto);
            var library = await libraryResponse.Content.ReadFromJsonAsync<Library>();

            var bookDto = new CreateBookDto
            {
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = 29.99m,
                LibraryId = library!.Id
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/books", bookDto);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var createdBook = await response.Content.ReadFromJsonAsync<Book>();
            Assert.NotNull(createdBook);
            Assert.Equal(bookDto.Title, createdBook.Title);
            Assert.Equal(bookDto.Author, createdBook.Author);
            Assert.True(createdBook.Id > 0);
        }

        [Fact]
        public async Task CreateBook_ReturnsBadRequest_WhenTitleIsMissing()
        {
            // Arrange - Primero crear una librería
            var libraryDto = new CreateLibraryDto
            {
                Name = "Test Library",
                Address = "123 Test St",
                City = "Test City",
                Phone = "555-1234"
            };
            var libraryResponse = await _client.PostAsJsonAsync("/api/libraries", libraryDto);
            var library = await libraryResponse.Content.ReadFromJsonAsync<Library>();

            var bookDto = new
            {
                Title = "", // Empty title
                Author = "Test Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = 29.99,
                LibraryId = library!.Id
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/books", bookDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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

            // Act
            var response = await _client.PostAsJsonAsync("/api/books", bookDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetBookById_ReturnsOk_WhenBookExists()
        {
            // Arrange - Crear librería y libro
            var libraryDto = new CreateLibraryDto
            {
                Name = "Test Library",
                Address = "123 Test St",
                City = "Test City",
                Phone = "555-1234"
            };
            var libraryResponse = await _client.PostAsJsonAsync("/api/libraries", libraryDto);
            var library = await libraryResponse.Content.ReadFromJsonAsync<Library>();

            var bookDto = new CreateBookDto
            {
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = 29.99m,
                LibraryId = library!.Id
            };
            var createResponse = await _client.PostAsJsonAsync("/api/books", bookDto);
            var createdBook = await createResponse.Content.ReadFromJsonAsync<Book>();

            // Act
            var response = await _client.GetAsync($"/api/books/{createdBook!.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var retrievedBook = await response.Content.ReadFromJsonAsync<Book>();
            Assert.NotNull(retrievedBook);
            Assert.Equal(createdBook.Id, retrievedBook.Id);
            Assert.Equal(bookDto.Title, retrievedBook.Title);
        }

        [Fact]
        public async Task UpdateBook_ReturnsOk_WhenBookExists()
        {
            // Arrange - Crear librería y libro
            var libraryDto = new CreateLibraryDto
            {
                Name = "Test Library",
                Address = "123 Test St",
                City = "Test City",
                Phone = "555-1234"
            };
            var libraryResponse = await _client.PostAsJsonAsync("/api/libraries", libraryDto);
            var library = await libraryResponse.Content.ReadFromJsonAsync<Library>();

            var bookDto = new CreateBookDto
            {
                Title = "Original Title",
                Author = "Original Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = 29.99m,
                LibraryId = library!.Id
            };
            var createResponse = await _client.PostAsJsonAsync("/api/books", bookDto);
            var createdBook = await createResponse.Content.ReadFromJsonAsync<Book>();

            var updateDto = new UpdateBookDto
            {
                Title = "Updated Title",
                Author = "Updated Author"
            };

            // Act
            var response = await _client.PutAsJsonAsync($"/api/books/{createdBook!.Id}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var updatedBook = await response.Content.ReadFromJsonAsync<Book>();
            Assert.NotNull(updatedBook);
            Assert.Equal("Updated Title", updatedBook.Title);
            Assert.Equal("Updated Author", updatedBook.Author);
        }

        [Fact]
        public async Task UpdateBook_ReturnsNotFound_WhenBookDoesNotExist()
        {
            // Arrange
            var updateDto = new UpdateBookDto
            {
                Title = "Updated Title"
            };

            // Act
            var response = await _client.PutAsJsonAsync("/api/books/9999", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteBook_ReturnsNoContent_WhenBookExists()
        {
            // Arrange - Crear librería y libro
            var libraryDto = new CreateLibraryDto
            {
                Name = "Test Library",
                Address = "123 Test St",
                City = "Test City",
                Phone = "555-1234"
            };
            var libraryResponse = await _client.PostAsJsonAsync("/api/libraries", libraryDto);
            var library = await libraryResponse.Content.ReadFromJsonAsync<Library>();

            var bookDto = new CreateBookDto
            {
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = 29.99m,
                LibraryId = library!.Id
            };
            var createResponse = await _client.PostAsJsonAsync("/api/books", bookDto);
            var createdBook = await createResponse.Content.ReadFromJsonAsync<Book>();

            // Act
            var response = await _client.DeleteAsync($"/api/books/{createdBook!.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            // Verify deletion
            var getResponse = await _client.GetAsync($"/api/books/{createdBook.Id}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteBook_ReturnsNotFound_WhenBookDoesNotExist()
        {
            // Act
            var response = await _client.DeleteAsync("/api/books/9999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateBook_ReturnsBadRequest_WhenPriceIsInvalid()
        {
            // Arrange - Primero crear una librería
            var libraryDto = new CreateLibraryDto
            {
                Name = "Test Library",
                Address = "123 Test St",
                City = "Test City",
                Phone = "555-1234"
            };
            var libraryResponse = await _client.PostAsJsonAsync("/api/libraries", libraryDto);
            var library = await libraryResponse.Content.ReadFromJsonAsync<Library>();

            var bookDto = new
            {
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "978-1234567890",
                PublicationYear = 2023,
                Price = -10, // Invalid price
                LibraryId = library!.Id
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/books", bookDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
