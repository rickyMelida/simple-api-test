using BookstoreApi.Models;

namespace BookstoreApi.Repositories
{
    /// <summary>
    /// TODO: Implementar el repositorio para gestionar libros en memoria.
    /// Debe almacenar libros en una lista y generar IDs automáticamente.
    /// </summary>
    public class BookRepository : IBookRepository
    {
        // TODO: Agregar una lista privada para almacenar libros en memoria
        // TODO: Agregar un contador para generar IDs únicos

        public Task<IEnumerable<Book>> GetAllAsync()
        {
            // TODO: Implementar - Retornar todos los libros
            throw new NotImplementedException();
        }

        public Task<Book?> GetByIdAsync(int id)
        {
            // TODO: Implementar - Buscar y retornar un libro por ID, o null si no existe
            throw new NotImplementedException();
        }

        public Task<Book> CreateAsync(Book book)
        {
            // TODO: Implementar - Asignar ID al libro, agregarlo a la lista y retornarlo
            throw new NotImplementedException();
        }

        public Task<Book?> UpdateAsync(int id, Book book)
        {
            // TODO: Implementar - Buscar el libro, actualizar sus propiedades y retornarlo
            // TODO: Retornar null si el libro no existe
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            // TODO: Implementar - Eliminar el libro de la lista
            // TODO: Retornar true si se eliminó, false si no existía
            throw new NotImplementedException();
        }

        public Task<bool> ExistsAsync(int id)
        {
            // TODO: Implementar - Verificar si existe un libro con ese ID
            throw new NotImplementedException();
        }
    }
}
