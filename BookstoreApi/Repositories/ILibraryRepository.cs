using BookstoreApi.Models;

namespace BookstoreApi.Repositories
{
    public interface ILibraryRepository
    {
        Task<IEnumerable<Library>> GetAllAsync();
        Task<Library?> GetByIdAsync(int id);
        Task<Library> CreateAsync(Library library);
        Task<Library?> UpdateAsync(int id, Library library);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
