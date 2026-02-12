using BookstoreApi.Context;
using BookstoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreApi.Repositories
{
    public class LibraryRepository : ILibraryRepository
    {
        private readonly BookstoreContext _context;

        public LibraryRepository(BookstoreContext bookstoreContext)
        {
            _context = bookstoreContext;
        }
        
        public async Task<IEnumerable<Library>> GetAllAsync()
        {
            return await _context.Libraries.ToListAsync();
        }

        public async Task<Library?> GetByIdAsync(int id)
        {
            return await _context.Libraries.FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Library> CreateAsync(Library library)
        {
            _context.Libraries.Add(library);
            await _context.SaveChangesAsync();
            return library;
        }

        public async Task<Library?> UpdateAsync(int id, Library library)
        {
            _context.Libraries.Update(library);
            await _context.SaveChangesAsync();
            return library;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var library = await _context.Libraries.FirstOrDefaultAsync(l => l.Id == id);

            if (library == null)
                return false;

            _context.Libraries.Remove(library);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Libraries.AnyAsync(l => l.Id == id);
        }
    }
}
