using BookstoreApi.Models;

namespace BookstoreApi.Repositories
{
    /// <summary>
    /// TODO: Implementar el repositorio para gestionar librerías en memoria.
    /// Debe almacenar librerías en una lista y generar IDs automáticamente.
    /// </summary>
    public class LibraryRepository : ILibraryRepository
    {
        // TODO: Agregar una lista privada para almacenar librerías en memoria
        // TODO: Agregar un contador para generar IDs únicos

        public Task<IEnumerable<Library>> GetAllAsync()
        {
            // TODO: Implementar - Retornar todas las librerías
            throw new NotImplementedException();
        }

        public Task<Library?> GetByIdAsync(int id)
        {
            // TODO: Implementar - Buscar y retornar una librería por ID, o null si no existe
            throw new NotImplementedException();
        }

        public Task<Library> CreateAsync(Library library)
        {
            // TODO: Implementar - Asignar ID a la librería, agregarla a la lista y retornarla
            throw new NotImplementedException();
        }

        public Task<Library?> UpdateAsync(int id, Library library)
        {
            // TODO: Implementar - Buscar la librería, actualizar sus propiedades y retornarla
            // TODO: Retornar null si la librería no existe
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            // TODO: Implementar - Eliminar la librería de la lista
            // TODO: Retornar true si se eliminó, false si no existía
            throw new NotImplementedException();
        }

        public Task<bool> ExistsAsync(int id)
        {
            // TODO: Implementar - Verificar si existe una librería con ese ID
            throw new NotImplementedException();
        }
    }
}
