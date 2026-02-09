using Microsoft.AspNetCore.Mvc;
using BookstoreApi.Models;
using BookstoreApi.DTOs;
using BookstoreApi.Repositories;

namespace BookstoreApi.Controllers
{
    /// <summary>
    /// TODO: Implementar el controlador de Libraries con operaciones CRUD.
    /// Debe manejar correctamente los códigos de estado HTTP y validaciones.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class LibrariesController : ControllerBase
    {
        private readonly ILibraryRepository _repository;

        public LibrariesController(ILibraryRepository repository)
        {
            _repository = repository;
        }

        // TODO: Implementar GET: api/libraries
        // Debe retornar 200 OK con la lista de todas las librerías (puede estar vacía)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Library>>> GetAllLibraries()
        {
            throw new NotImplementedException();
        }

        // TODO: Implementar GET: api/libraries/{id}
        // Debe retornar 200 OK si la librería existe
        // Debe retornar 404 Not Found si la librería no existe
        [HttpGet("{id}")]
        public async Task<ActionResult<Library>> GetLibrary(int id)
        {
            throw new NotImplementedException();
        }

        // TODO: Implementar POST: api/libraries
        // Debe validar que ModelState sea válido, si no retornar 400 Bad Request
        // Debe crear la librería y retornar 201 Created con la librería creada
        // Debe usar CreatedAtAction para incluir el Location header
        [HttpPost]
        public async Task<ActionResult<Library>> CreateLibrary([FromBody] CreateLibraryDto libraryDto)
        {
            throw new NotImplementedException();
        }

        // TODO: Implementar PUT: api/libraries/{id}
        // Debe validar que ModelState sea válido, si no retornar 400 Bad Request
        // Debe verificar que la librería existe, si no retornar 404 Not Found
        // Debe actualizar solo los campos proporcionados (actualización parcial)
        // Debe retornar 200 OK con la librería actualizada
        [HttpPut("{id}")]
        public async Task<ActionResult<Library>> UpdateLibrary(int id, [FromBody] UpdateLibraryDto libraryDto)
        {
            throw new NotImplementedException();
        }

        // TODO: Implementar DELETE: api/libraries/{id}
        // Debe verificar que la librería existe, si no retornar 404 Not Found
        // Debe eliminar la librería y retornar 204 No Content
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteLibrary(int id)
        {
            throw new NotImplementedException();
        }
    }
}
