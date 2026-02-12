using BookstoreApi.DTOs;
using BookstoreApi.Models;
using BookstoreApi.Repositories;

namespace BookstoreApi.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<Book> CreateBook(CreateBookDto book)
        {
            try 
            {
                var bookEntity = new Book
                {
                    Title = book.Title,
                    Author = book.Author,
                    PublicationYear = book.PublicationYear,
                    LibraryId = book.LibraryId
                };

                return await _bookRepository.CreateAsync(bookEntity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear el libro", ex);
            }
        }

        public async Task<bool> DeleteBook(int id)
        {
            try
            {
                return await _bookRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar el libro", ex);
            }
        }

        public async Task<List<Book>> GetAllBooks()
        {
            try
            {
                var books = await _bookRepository.GetAllAsync();
                return books.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los libros", ex);
            }
        }

        public async Task<Book> GetBookById(int id)
        {
            try
            {
                var book = await _bookRepository.GetByIdAsync(id);
                if (book == null)
                    throw new Exception("Libro no encontrado");
                return book;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el libro", ex);
            }
        }

        public async Task<Book?> UpdateBook(int id, UpdateBookDto book)
        {
            try
            {
                var bookEntity = await _bookRepository.GetByIdAsync(id);
                if (bookEntity == null)
                    throw new Exception("Libro no encontrado");
                
                var bookToUpdate = new Book
                {
                    Id = id,
                    Title = book.Title ?? bookEntity.Title,
                    Author = book.Author ?? bookEntity.Author,
                    PublicationYear = book.PublicationYear ?? bookEntity.PublicationYear,
                    LibraryId = book.LibraryId ?? bookEntity.LibraryId
                };
                
                return await _bookRepository.UpdateAsync(id, bookToUpdate);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar el libro", ex);
            }
        }
    }
}