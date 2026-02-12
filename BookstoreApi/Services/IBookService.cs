using BookstoreApi.DTOs;
using BookstoreApi.Models;

namespace BookstoreApi.Services
{
    public interface IBookService
    {
        Task<List<Book>> GetAllBooks();
        Task<Book> GetBookById(int id);
        Task<Book> CreateBook(CreateBookDto book);
        Task<Book> UpdateBook(int id, UpdateBookDto book);
        Task<bool> DeleteBook(int id);
    }
}