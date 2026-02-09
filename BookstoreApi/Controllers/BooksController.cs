using Microsoft.AspNetCore.Mvc;
using BookstoreApi.Models;
using BookstoreApi.DTOs;
using BookstoreApi.Repositories;

namespace BookstoreApi.Controllers
{
    /// <summary>
    /// TODO: Implementar el controlador de Books con operaciones CRUD.
    /// Debe manejar correctamente los códigos de estado HTTP y validaciones.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _repository;
        private readonly ILibraryRepository _libraryRepository;

        public BooksController(IBookRepository repository, ILibraryRepository libraryRepository)
        {
            _repository = repository;
            _libraryRepository = libraryRepository;
        }

        // TODO: Implementar GET: api/books
        // Debe retornar 200 OK con la lista de todos los libros (puede estar vacía)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAllBooks()
        {
            throw new NotImplementedException();
        }

        // TODO: Implementar GET: api/books/{id}
        // Debe retornar 200 OK si el libro existe
        // Debe retornar 404 Not Found si el libro no existe
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            throw new NotImplementedException();
        }

        // TODO: Implementar POST: api/books
        // Debe validar que ModelState sea válido, si no retornar 400 Bad Request
        // Debe validar que la librería (LibraryId) exista, si no retornar 400 Bad Request
        // Debe crear el libro y retornar 201 Created con el libro creado
        // Debe usar CreatedAtAction para incluir el Location header
        [HttpPost]
        public async Task<ActionResult<Book>> CreateBook([FromBody] CreateBookDto bookDto)
        {
            throw new NotImplementedException();
        }

        // TODO: Implementar PUT: api/books/{id}
        // Debe validar que ModelState sea válido, si no retornar 400 Bad Request
        // Debe verificar que el libro existe, si no retornar 404 Not Found
        // Debe actualizar solo los campos proporcionados (actualización parcial)
        // Si se proporciona LibraryId, validar que la librería existe
        // Debe retornar 200 OK con el libro actualizado
        [HttpPut("{id}")]
        public async Task<ActionResult<Book>> UpdateBook(int id, [FromBody] UpdateBookDto bookDto)
        {
            throw new NotImplementedException();
        }

        // TODO: Implementar DELETE: api/books/{id}
        // Debe verificar que el libro existe, si no retornar 404 Not Found
        // Debe eliminar el libro y retornar 204 No Content
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBook(int id)
        {
            throw new NotImplementedException();
        }
    }
}
