using BookstoreApi.DTOs;
using BookstoreApi.Models;
using BookstoreApi.Repositories;

namespace BookstoreApi.Services
{
    public class LibraryService : ILibraryService 
    {
        private readonly ILibraryRepository _libraryRepository;

        public LibraryService(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }
    
        public async Task<Library> CreateLibrary(CreateLibraryDto library)
        {
            try
            {
                var libraryEntity = new Library
                {
                    Name = library.Name,
                    Address = library.Address,
                    City = library.City,
                    Phone = library.Phone
                };

                return await _libraryRepository.CreateAsync(libraryEntity);
            }
            catch (Exception ex)
            {
                // Manejar la excepción (puedes registrar el error o lanzar una excepción personalizada)
                throw new Exception("Error al crear la librería", ex);
            }
        }

        public async Task<bool> DeleteLibrary(int id)
        {
            try
            {
                return await _libraryRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                // Manejar la excepción (puedes registrar el error o lanzar una excepción personalizada)
                throw new Exception("Error al eliminar la librería", ex);
            }
        }

        public async Task<List<Library>> GetAllLibraries()
        {
            try
            {
                var libraries = await _libraryRepository.GetAllAsync();
                return libraries.ToList();
            }
            catch (Exception ex)
            {
                // Manejar la excepción (puedes registrar el error o lanzar una excepción personalizada)
                throw new Exception("Error al obtener las librerías", ex);
            }
        }

        public async Task<Library> GetLibraryById(int id)
        {
            try
            {
                var library = await _libraryRepository.GetByIdAsync(id);
                if (library == null)
                    throw new Exception("Librería no encontrada");
                return library;
            }
            catch (Exception ex)
            {
                // Manejar la excepción (puedes registrar el error o lanzar una excepción personalizada)
                throw new Exception("Error al obtener la librería", ex);
            }
        }

        public async Task<Library?> UpdateLibrary(int id, UpdateLibraryDto library)
        {
            try
            {
                var existingLibrary = await _libraryRepository.GetByIdAsync(id);
                if (existingLibrary == null)
                    throw new Exception("Librería no encontrada");

                var libraryToUpdate = new Library
                {
                    Id = id,
                    Name = library.Name ?? existingLibrary.Name,
                    Address = library.Address ?? existingLibrary.Address,
                    City = library.City ?? existingLibrary.City,
                    Phone = library.Phone ?? existingLibrary.Phone
                };
                return await _libraryRepository.UpdateAsync(id, libraryToUpdate);
            }
            catch (Exception ex)
            {
                // Manejar la excepción (puedes registrar el error o lanzar una excepción personalizada)
                throw new Exception("Error al actualizar la librería", ex);
            }
        }
    }
}