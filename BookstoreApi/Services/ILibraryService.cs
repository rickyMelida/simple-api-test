using BookstoreApi.DTOs;
using BookstoreApi.Models;

namespace BookstoreApi.Services
{
    public interface ILibraryService
    {
        Task<List<Library>> GetAllLibraries();
        Task<Library> GetLibraryById(int id);
        Task<Library> CreateLibrary(CreateLibraryDto library);
        Task<Library> UpdateLibrary(int id, UpdateLibraryDto library);
        Task<bool> DeleteLibrary(int id);
    }
}