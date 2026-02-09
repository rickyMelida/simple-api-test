# 📝 REQUISITOS DE LA PRUEBA TÉCNICA

## 🎯 Objetivo

Implementar una API REST para gestionar libros y librerías. Se proporcionan **21 pruebas unitarias** que validan tu implementación. Tu código debe hacer que **todas las pruebas pasen**.

---

## 📋 Lo que YA está implementado (NO modificar)

✅ **Modelos de dominio** (Book, Library)  
✅ **DTOs** (CreateBookDto, UpdateBookDto, CreateLibraryDto, UpdateLibraryDto)  
✅ **Interfaces de repositorios** (IBookRepository, ILibraryRepository)  
✅ **21 Pruebas unitarias** completas  
✅ **Configuración del proyecto** (Program.cs, dependencias)

---

## 🔨 Lo que DEBES implementar

### 1️⃣ BookRepository.cs
Implementar el repositorio que gestiona libros **en memoria** (sin base de datos).

**Requisitos**:
- ✅ Usar una `List<Book>` para almacenar los libros
- ✅ Generar IDs automáticamente (empezando en 1, incrementando)
- ✅ Implementar los 6 métodos de la interfaz `IBookRepository`:
  - `GetAllAsync()`: Retornar todos los libros
  - `GetByIdAsync(id)`: Retornar libro por ID o null
  - `CreateAsync(book)`: Asignar ID y agregar a la lista
  - `UpdateAsync(id, book)`: Actualizar libro existente
  - `DeleteAsync(id)`: Eliminar libro
  - `ExistsAsync(id)`: Verificar si existe

### 2️⃣ LibraryRepository.cs
Implementar el repositorio que gestiona librerías **en memoria**.

**Requisitos**:
- ✅ Usar una `List<Library>` para almacenar las librerías
- ✅ Generar IDs automáticamente (empezando en 1, incrementando)
- ✅ Implementar los 6 métodos de la interfaz `ILibraryRepository`
  - Similar a BookRepository pero para Library

### 3️⃣ BooksController.cs
Implementar el controlador REST para el CRUD de libros.

**Requisitos**:

#### GET `/api/books`
- ✅ Retornar **200 OK** con lista de libros (puede estar vacía)

#### GET `/api/books/{id}`
- ✅ Retornar **200 OK** con el libro si existe
- ✅ Retornar **404 Not Found** si no existe
- ✅ Incluir mensaje descriptivo en 404: `{ "message": "Book with ID {id} not found" }`

#### POST `/api/books`
- ✅ Validar `ModelState`, retornar **400 Bad Request** si es inválido
- ✅ Verificar que `LibraryId` exista, retornar **400 Bad Request** si no existe
- ✅ Crear el libro y retornar **201 Created**
- ✅ Usar `CreatedAtAction(nameof(GetBook), new { id = ... }, book)` para incluir Location header
- ✅ Mapear los campos del DTO al modelo Book

#### PUT `/api/books/{id}`
- ✅ Validar `ModelState`, retornar **400 Bad Request** si es inválido
- ✅ Verificar que el libro existe, retornar **404 Not Found** si no
- ✅ Actualizar **solo los campos proporcionados** (actualización parcial)
- ✅ Si se proporciona `LibraryId`, validar que la librería existe
- ✅ Retornar **200 OK** con el libro actualizado

#### DELETE `/api/books/{id}`
- ✅ Verificar que el libro existe, retornar **404 Not Found** si no
- ✅ Eliminar el libro y retornar **204 No Content**

### 4️⃣ LibrariesController.cs
Implementar el controlador REST para el CRUD de librerías.

**Requisitos** (similares a BooksController):

#### GET `/api/libraries`
- ✅ Retornar **200 OK** con lista de librerías

#### GET `/api/libraries/{id}`
- ✅ Retornar **200 OK** si existe
- ✅ Retornar **404 Not Found** si no existe

#### POST `/api/libraries`
- ✅ Validar `ModelState`
- ✅ Crear librería y retornar **201 Created**
- ✅ Usar `CreatedAtAction`

#### PUT `/api/libraries/{id}`
- ✅ Validar `ModelState`
- ✅ Verificar existencia
- ✅ Actualización parcial
- ✅ Retornar **200 OK**

#### DELETE `/api/libraries/{id}`
- ✅ Verificar existencia
- ✅ Retornar **204 No Content**

---

## ✅ Validaciones Implementadas (Ya en los DTOs)

### Book
- `Title`: Requerido, 1-200 caracteres
- `Author`: Requerido, 1-100 caracteres
- `ISBN`: Requerido, formato `[\d-]{10,17}`
- `PublicationYear`: Rango 1000-9999
- `Price`: Rango 0.01-10000
- `LibraryId`: Requerido

### Library
- `Name`: Requerido, 1-200 caracteres
- `Address`: Requerido, 1-300 caracteres
- `City`: Requerido, 1-100 caracteres
- `Phone`: Formato de teléfono válido

---

## 🧪 Pruebas que Deben Pasar (21 tests)

### Books (13 tests)
1. ✅ `GetAllBooks_ReturnsOkWithEmptyList_WhenNoBooksExist` - GET lista vacía
2. ✅ `GetBookById_ReturnsNotFound_WhenBookDoesNotExist` - 404 para ID inexistente
3. ✅ `CreateBook_ReturnsCreated_WithValidData` - 201 al crear
4. ✅ `CreateBook_ReturnsBadRequest_WhenTitleIsMissing` - 400 sin título
5. ✅ `CreateBook_ReturnsBadRequest_WhenLibraryDoesNotExist` - 400 librería inválida
6. ✅ `GetBookById_ReturnsOk_WhenBookExists` - 200 OK
7. ✅ `UpdateBook_ReturnsOk_WhenBookExists` - 200 al actualizar
8. ✅ `UpdateBook_ReturnsNotFound_WhenBookDoesNotExist` - 404 al actualizar inexistente
9. ✅ `DeleteBook_ReturnsNoContent_WhenBookExists` - 204 al eliminar
10. ✅ `DeleteBook_ReturnsNotFound_WhenBookDoesNotExist` - 404 al eliminar inexistente
11. ✅ `CreateBook_ReturnsBadRequest_WhenPriceIsInvalid` - 400 precio inválido

### Libraries (10 tests)
12. ✅ `GetAllLibraries_ReturnsOk_WithEmptyList` - GET lista vacía
13. ✅ `GetLibraryById_ReturnsNotFound_WhenLibraryDoesNotExist` - 404
14. ✅ `CreateLibrary_ReturnsCreated_WithValidData` - 201
15. ✅ `CreateLibrary_ReturnsBadRequest_WhenNameIsMissing` - 400
16. ✅ `GetLibraryById_ReturnsOk_WhenLibraryExists` - 200
17. ✅ `UpdateLibrary_ReturnsOk_WhenLibraryExists` - 200
18. ✅ `UpdateLibrary_ReturnsNotFound_WhenLibraryDoesNotExist` - 404
19. ✅ `DeleteLibrary_ReturnsNoContent_WhenLibraryExists` - 204
20. ✅ `DeleteLibrary_ReturnsNotFound_WhenLibraryDoesNotExist` - 404
21. ✅ `CreateLibrary_ReturnsBadRequest_WhenAddressIsMissing` - 400

---

## 📊 Tabla de Códigos HTTP Requeridos

| Endpoint | Éxito | Error |
|----------|-------|-------|
| GET `/api/books` | 200 OK | - |
| GET `/api/books/{id}` | 200 OK | 404 Not Found |
| POST `/api/books` | 201 Created | 400 Bad Request |
| PUT `/api/books/{id}` | 200 OK | 404 Not Found, 400 Bad Request |
| DELETE `/api/books/{id}` | 204 No Content | 404 Not Found |

*(Igual para `/api/libraries`)*

---

## 🚀 Cómo Completar la Prueba

### Paso 1: Implementar Repositorios
```bash
# Editar BookstoreApi/Repositories/BookRepository.cs
# Editar BookstoreApi/Repositories/LibraryRepository.cs
```

### Paso 2: Implementar Controladores
```bash
# Editar BookstoreApi/Controllers/BooksController.cs
# Editar BookstoreApi/Controllers/LibrariesController.cs
```

### Paso 3: Ejecutar Tests
```bash
dotnet test
```

### Paso 4: Verificar Resultados
```bash
# Debes ver: "21 tests passed"
# Si algún test falla, revisar el mensaje de error
```

---

## 💡 Tips y Ayudas

### Para Repositorios:
```csharp
// Estructura sugerida
private readonly List<Book> _books = new();
private int _nextId = 1;

// Para CreateAsync:
book.Id = _nextId++;
_books.Add(book);
return Task.FromResult(book);

// Para búsquedas:
var book = _books.FirstOrDefault(b => b.Id == id);
```

### Para Controladores:
```csharp
// Retornar 200 OK:
return Ok(data);

// Retornar 201 Created:
return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);

// Retornar 204 No Content:
return NoContent();

// Retornar 404 Not Found:
return NotFound(new { message = "..." });

// Retornar 400 Bad Request:
return BadRequest(ModelState);
// o
return BadRequest(new { message = "..." });

// Validar ModelState:
if (!ModelState.IsValid)
{
    return BadRequest(ModelState);
}
```

### Para Actualizaciones Parciales:
```csharp
// Solo actualizar campos no nulos
if (dto.Title != null) existing.Title = dto.Title;
if (dto.Price.HasValue) existing.Price = dto.Price.Value;
```

---

## 🎯 Criterios de Éxito

✅ **Todos los 21 tests pasan** (requisito obligatorio)  
✅ Código compila sin errores ni warnings  
✅ Implementación correcta de códigos HTTP  
✅ Validaciones funcionan correctamente  
✅ Manejo apropiado de casos edge (listas vacías, IDs inexistentes)  

---

## ⏱️ Tiempo Estimado

- **Repositorios**: 15-20 minutos
- **Controladores**: 30-40 minutos
- **Testing y ajustes**: 10-15 minutos
- **Total**: 60-75 minutos

---

## 📚 Recursos Útiles

- [API_EXAMPLES.md](API_EXAMPLES.md) - Ejemplos de requests/responses esperados
- [TESTING_GUIDE.md](TESTING_GUIDE.md) - Explicación detallada de cada test

---

## ✨ Bonus (Opcional)

Si terminas antes y quieres demostrar más habilidades:
- ✅ Agregar logging en los controladores
- ✅ Agregar comentarios XML en los métodos públicos
- ✅ Implementar manejo de excepciones personalizado
- ✅ Agregar más validaciones de negocio

---

## 🚫 Lo que NO debes hacer

❌ Modificar los tests  
❌ Modificar los modelos o DTOs  
❌ Modificar las interfaces  
❌ Cambiar los nombres de los métodos de controladores  
❌ Usar una base de datos real (debe ser en memoria)  

---

## ✅ Checklist de Implementación

### BookRepository
- [ ] Lista privada `_books` creada
- [ ] Contador `_nextId` inicializado
- [ ] `GetAllAsync()` implementado
- [ ] `GetByIdAsync()` implementado
- [ ] `CreateAsync()` implementado (con asignación de ID)
- [ ] `UpdateAsync()` implementado
- [ ] `DeleteAsync()` implementado
- [ ] `ExistsAsync()` implementado

### LibraryRepository
- [ ] Lista privada `_libraries` creada
- [ ] Contador `_nextId` inicializado
- [ ] Todos los métodos implementados

### BooksController
- [ ] `GetAllBooks()` retorna 200
- [ ] `GetBook(id)` retorna 200 o 404
- [ ] `CreateBook()` valida y retorna 201
- [ ] `CreateBook()` valida LibraryId
- [ ] `UpdateBook()` valida y retorna 200 o 404
- [ ] `UpdateBook()` soporta actualización parcial
- [ ] `DeleteBook()` retorna 204 o 404

### LibrariesController
- [ ] Todos los endpoints implementados
- [ ] Códigos HTTP correctos

### Verificación Final
- [ ] `dotnet build` - Sin errores
- [ ] `dotnet test` - 21/21 tests passing

---

**¡Buena suerte! 🚀**

Recuerda: El objetivo es hacer que **todos los tests pasen**. Los tests son la especificación completa de lo que debes implementar.
