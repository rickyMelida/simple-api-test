using Microsoft.AspNetCore.Mvc;
using BookstoreApi.Models;
using BookstoreApi.DTOs;
using BookstoreApi.Repositories;
using BookstoreApi.Services;

namespace BookstoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrariesController : ControllerBase
    {
        private readonly ILibraryService _libraryService;

        public LibrariesController(ILibraryService libraryService)
        {
            _libraryService = libraryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Library>>> GetAllLibraries()
        {
            var libraries = await _libraryService.GetAllLibraries();
            return Ok(libraries);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Library>> GetLibrary(int id)
        {
            var library = await _libraryService.GetLibraryById(id);
            if (library == null)
                return NotFound();

            return Ok(library);
        }

        [HttpPost]
        public async Task<ActionResult<Library>> CreateLibrary([FromBody] CreateLibraryDto libraryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var libraryAdded = await _libraryService.CreateLibrary(libraryDto);

            return CreatedAtAction(nameof(GetLibrary), new { id = libraryAdded.Id }, libraryAdded);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Library>> UpdateLibrary(int id, [FromBody] UpdateLibraryDto libraryDto)
        {
            var libraryUpdated = await _libraryService.UpdateLibrary(id, libraryDto);

            if (libraryUpdated == null)
                return NotFound();

            return Ok(libraryUpdated);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteLibrary(int id)
        {
            var deleted = await _libraryService.DeleteLibrary(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
