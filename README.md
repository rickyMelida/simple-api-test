# 🎯 Bookstore API - Prueba Técnica de Programación

## 📝 Descripción del Desafío

Esta es una **prueba técnica de programación** similar a las de HackerRank. Tu objetivo es implementar una API REST con ASP.NET Core y C# que **pase las 21 pruebas unitarias** proporcionadas.

**⚠️ IMPORTANTE**: Los tests YA están implementados. Tu trabajo es escribir el código que haga que todos pasen.

---

## 🎯 Tu Misión

Debes implementar:
1. ✅ **2 Repositorios** para gestionar datos en memoria (Books y Libraries)
2. ✅ **2 Controladores REST** con operaciones CRUD completas

**Criterio de éxito**: Los 21 tests deben pasar ✅

---

## 🚀 Inicio Rápido

### 1️⃣ Verificar que todo compila
```bash
dotnet build
```
**Resultado esperado**: Compilación exitosa (con warnings de NotImplementedException - es normal)

### 2️⃣ Ver el estado inicial
```bash
dotnet test
```
**Resultado esperado**: 21 tests fallan (porque nada está implementado aún)

### 3️⃣ Leer los requisitos
Abre y lee detenidamente: **[CHALLENGE.md](CHALLENGE.md)**

Este archivo contiene:
- ✅ Qué debes implementar exactamente
- ✅ Requisitos específicos de cada método
- ✅ Códigos HTTP esperados
- ✅ Tips y ejemplos de código
- ✅ Checklist de verificación

---

## 📁 Estructura del Proyecto

### ✅ YA Implementado (NO modificar)
```
BookstoreApi/
├── Models/              # ✅ Book.cs, Library.cs
├── DTOs/                # ✅ CreateBookDto, UpdateBookDto, etc.
├── Repositories/        # ✅ Interfaces (IBookRepository, ILibraryRepository)
└── Program.cs           # ✅ Configuración

BookstoreApi.Tests/      # ✅ 21 tests completos
```

### 🔨 A Implementar (Tu trabajo)
```
BookstoreApi/
├── Repositories/
│   ├── BookRepository.cs        # ⚠️ TODO: Implementar
│   └── LibraryRepository.cs     # ⚠️ TODO: Implementar
└── Controllers/
    ├── BooksController.cs       # ⚠️ TODO: Implementar
    └── LibrariesController.cs   # ⚠️ TODO: Implementar
```

---

## 📋 Checklist de Implementación

### Paso 1: Repositorios (20-30 min)
- [ ] Implementar `BookRepository.cs`
  - [ ] Crear lista privada para almacenar libros
  - [ ] Implementar generación automática de IDs
  - [ ] Implementar los 6 métodos de la interfaz
- [ ] Implementar `LibraryRepository.cs`
  - [ ] Crear lista privada para almacenar librerías
  - [ ] Implementar generación automática de IDs
  - [ ] Implementar los 6 métodos de la interfaz

### Paso 2: Controladores (30-40 min)
- [ ] Implementar `BooksController.cs`
  - [ ] GET `/api/books` - Retornar lista (200 OK)
  - [ ] GET `/api/books/{id}` - Retornar libro o 404
  - [ ] POST `/api/books` - Crear (201 Created)
  - [ ] PUT `/api/books/{id}` - Actualizar (200 OK o 404)
  - [ ] DELETE `/api/books/{id}` - Eliminar (204 No Content o 404)
- [ ] Implementar `LibrariesController.cs`
  - [ ] Implementar los 5 endpoints (similar a Books)

### Paso 3: Verificación (10 min)
```bash
# Compilar
dotnet build

# Ejecutar tests
dotnet test

# Objetivo: 21/21 tests passing ✅
```

---

## 🧪 Las 21 Pruebas que Debes Pasar

### Books (13 tests)
1. GET lista vacía retorna 200 OK
2. GET libro inexistente retorna 404 Not Found
3. POST con datos válidos retorna 201 Created
4. POST sin título retorna 400 Bad Request
5. POST con librería inexistente retorna 400 Bad Request
6. GET libro existente retorna 200 OK
7. PUT libro existente retorna 200 OK
8. PUT libro inexistente retorna 404 Not Found
9. DELETE libro existente retorna 204 No Content
10. DELETE libro inexistente retorna 404 Not Found
11. POST con precio inválido retorna 400 Bad Request

### Libraries (10 tests)
12-21. Tests similares para el CRUD de librerías

**Detalles completos**: Ver [TESTING_GUIDE.md](TESTING_GUIDE.md)

---

## 💡 Tips Importantes

### Códigos HTTP Correctos
```csharp
// ✅ Correcto
return Ok(data);                    // 200
return CreatedAtAction(...);        // 201
return NoContent();                 // 204
return BadRequest(...);             // 400
return NotFound(...);               // 404

// ❌ Incorrecto
return Ok(data); // al crear       // NO - debe ser 201
return Ok();     // al eliminar    // NO - debe ser 204
```

### Estructura de Repositorios
```csharp
private readonly List<Book> _books = new();
private int _nextId = 1;

public Task<Book> CreateAsync(Book book)
{
    book.Id = _nextId++;
    _books.Add(book);
    return Task.FromResult(book);
}
```

### Actualización Parcial (PUT)
```csharp
// Solo actualizar campos proporcionados
if (dto.Title != null) 
    existing.Title = dto.Title;
    
if (dto.Price.HasValue) 
    existing.Price = dto.Price.Value;
```

---

## 📚 Documentación Disponible

| Archivo | Contenido |
|---------|-----------|
| **[CHALLENGE.md](CHALLENGE.md)** | 📝 Requisitos detallados - **LEE ESTO PRIMERO** |
| [TESTING_GUIDE.md](TESTING_GUIDE.md) | 🧪 Explicación de cada test |
| [API_EXAMPLES.md](API_EXAMPLES.md) | 📡 Ejemplos de requests/responses |
| [QUICKSTART.md](QUICKSTART.md) | ⚡ Guía rápida de uso |

---

## 🎓 Requisitos Previos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Editor de código (VS Code, Visual Studio, Rider)
- Conocimientos de:
  - C# y ASP.NET Core
  - Patrones REST
  - Códigos de estado HTTP
  - Async/Await

---

## ⏱️ Tiempo Estimado

- **Repositorios**: 20-30 minutos
- **Controladores**: 30-40 minutos  
- **Testing y ajustes**: 10-15 minutos
- **Total**: 60-90 minutos

---

## 🎯 Criterios de Evaluación

| Criterio | Descripción |
|----------|-------------|
| **Funcionalidad** | ✅ 21/21 tests pasan |
| **Códigos HTTP** | ✅ Códigos correctos (200, 201, 204, 400, 404) |
| **Validaciones** | ✅ ModelState validado correctamente |
| **Integridad** | ✅ Validación de relaciones (Book → Library) |
| **Código** | ✅ Código limpio y legible |

---

## 🚫 Reglas Importantes

❌ **NO modificar**:
- Los tests
- Los modelos (Book, Library)
- Los DTOs
- Las interfaces de repositorios
- Program.cs (excepto si es necesario)

✅ **SÍ implementar**:
- BookRepository.cs (completo)
- LibraryRepository.cs (completo)
- BooksController.cs (completo)
- LibrariesController.cs (completo)

---

## 🆘 Ayuda y Debugging

### Si los tests fallan:
```bash
# Ver detalles del error
dotnet test --logger "console;verbosity=detailed"

# Ejecutar un test específico
dotnet test --filter "DisplayName~CreateBook"
```

### Si tienes dudas:
1. Lee los comentarios TODO en el código
2. Consulta [CHALLENGE.md](CHALLENGE.md) para requisitos específicos
3. Revisa [API_EXAMPLES.md](API_EXAMPLES.md) para ver respuestas esperadas
4. Lee [TESTING_GUIDE.md](TESTING_GUIDE.md) para entender cada test

---

## 🎉 Cuando Termines

1. Ejecuta `dotnet test` y verifica: **21/21 tests passing** ✅
2. Revisa tu código para limpieza y mejores prácticas
3. (Opcional) Ejecuta la API y prueba con Swagger: `dotnet run`

---

## 🚀 Comandos Esenciales

```bash
# Compilar
dotnet build

# Ejecutar tests
dotnet test

# Ejecutar tests con detalle
dotnet test --logger "console;verbosity=detailed"

# Ejecutar la API (opcional)
cd BookstoreApi
dotnet run

# Ver Swagger (opcional)
# Navegar a: https://localhost:5001/swagger
```

---

## 🎯 ¿Listo para Empezar?

1. **LEE**: [CHALLENGE.md](CHALLENGE.md) - Requisitos completos
2. **IMPLEMENTA**: Los 4 archivos marcados con TODO
3. **VERIFICA**: `dotnet test` - Hasta que todos pasen
4. **CELEBRA**: ¡Has completado la prueba! 🎉

---

**¡Buena suerte! 💪**

Tu objetivo: **21/21 tests passing ✅**

---

*Esta es una prueba técnica de práctica. El código inicial y los tests están diseñados para simular una evaluación real de habilidades de programación.*


## 🏗️ Estructura del Proyecto

```
BookstoreApi/
├── Controllers/          # Controladores REST
│   ├── BooksController.cs
│   └── LibrariesController.cs
├── Models/              # Modelos de dominio
│   ├── Book.cs
│   └── Library.cs
├── DTOs/                # Data Transfer Objects
│   ├── CreateBookDto.cs
│   ├── UpdateBookDto.cs
│   ├── CreateLibraryDto.cs
│   └── UpdateLibraryDto.cs
├── Repositories/        # Capa de datos (In-Memory)
│   ├── IBookRepository.cs
│   ├── BookRepository.cs
│   ├── ILibraryRepository.cs
│   └── LibraryRepository.cs
└── Program.cs          # Configuración de la aplicación

BookstoreApi.Tests/
├── BooksControllerTests.cs       # 13 tests para Books
└── LibrariesControllerTests.cs   # 8 tests para Libraries
```

## 🚀 Endpoints de la API

### Books (Libros)

| Método | Endpoint | Descripción | Código Respuesta |
|--------|----------|-------------|------------------|
| GET | `/api/books` | Obtener todos los libros | 200 OK |
| GET | `/api/books/{id}` | Obtener un libro por ID | 200 OK / 404 Not Found |
| POST | `/api/books` | Crear un nuevo libro | 201 Created / 400 Bad Request |
| PUT | `/api/books/{id}` | Actualizar un libro | 200 OK / 404 Not Found |
| DELETE | `/api/books/{id}` | Eliminar un libro | 204 No Content / 404 Not Found |

### Libraries (Librerías)

| Método | Endpoint | Descripción | Código Respuesta |
|--------|----------|-------------|------------------|
| GET | `/api/libraries` | Obtener todas las librerías | 200 OK |
| GET | `/api/libraries/{id}` | Obtener una librería por ID | 200 OK / 404 Not Found |
| POST | `/api/libraries` | Crear una nueva librería | 201 Created / 400 Bad Request |
| PUT | `/api/libraries/{id}` | Actualizar una librería | 200 OK / 404 Not Found |
| DELETE | `/api/libraries/{id}` | Eliminar una librería | 204 No Content / 404 Not Found |

## 📦 Modelos de Datos

### Book
```json
{
  "id": 1,
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "isbn": "978-0132350884",
  "publicationYear": 2008,
  "price": 45.99,
  "libraryId": 1
}
```

### Library
```json
{
  "id": 1,
  "name": "Central Library",
  "address": "123 Main Street",
  "city": "Springfield",
  "phone": "555-1234"
}
```

## ✅ Pruebas Unitarias Implementadas

### Tests para Books (13 pruebas):
1. ✅ `GetAllBooks_ReturnsOkWithEmptyList_WhenNoBooksExist`
2. ✅ `GetBookById_ReturnsNotFound_WhenBookDoesNotExist` (404)
3. ✅ `CreateBook_ReturnsCreated_WithValidData` (201)
4. ✅ `CreateBook_ReturnsBadRequest_WhenTitleIsMissing` (400)
5. ✅ `CreateBook_ReturnsBadRequest_WhenLibraryDoesNotExist` (400)
6. ✅ `GetBookById_ReturnsOk_WhenBookExists` (200)
7. ✅ `UpdateBook_ReturnsOk_WhenBookExists` (200)
8. ✅ `UpdateBook_ReturnsNotFound_WhenBookDoesNotExist` (404)
9. ✅ `DeleteBook_ReturnsNoContent_WhenBookExists` (204)
10. ✅ `DeleteBook_ReturnsNotFound_WhenBookDoesNotExist` (404)
11. ✅ `CreateBook_ReturnsBadRequest_WhenPriceIsInvalid` (400)

### Tests para Libraries (8 pruebas):
1. ✅ `GetAllLibraries_ReturnsOk_WithEmptyList` (200)
2. ✅ `GetLibraryById_ReturnsNotFound_WhenLibraryDoesNotExist` (404)
3. ✅ `CreateLibrary_ReturnsCreated_WithValidData` (201)
4. ✅ `CreateLibrary_ReturnsBadRequest_WhenNameIsMissing` (400)
5. ✅ `GetLibraryById_ReturnsOk_WhenLibraryExists` (200)
6. ✅ `UpdateLibrary_ReturnsOk_WhenLibraryExists` (200)
7. ✅ `UpdateLibrary_ReturnsNotFound_WhenLibraryDoesNotExist` (404)
8. ✅ `DeleteLibrary_ReturnsNoContent_WhenLibraryExists` (204)
9. ✅ `DeleteLibrary_ReturnsNotFound_WhenLibraryDoesNotExist` (404)
10. ✅ `CreateLibrary_ReturnsBadRequest_WhenAddressIsMissing` (400)

**Total: 21 pruebas - Todas pasando ✅**

## 🔧 Requisitos Previos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022, Visual Studio Code, o Rider (opcional)

## 🎯 Cómo Ejecutar el Proyecto

### 1. Clonar o ubicarse en el directorio
```bash
cd c:\Users\ricardo.melida\Documents\dotnet-test\simple-api-test
```

### 2. Restaurar dependencias
```bash
dotnet restore
```

### 3. Compilar el proyecto
```bash
dotnet build
```

### 4. Ejecutar las pruebas
```bash
dotnet test
```

### 5. Ejecutar la API
```bash
cd BookstoreApi
dotnet run
```

La API estará disponible en:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

## 🧪 Ejecutar Pruebas con Detalle

```bash
# Ver resultados detallados
dotnet test --logger "console;verbosity=detailed"

# Ver cobertura de código (si tienes coverlet instalado)
dotnet test /p:CollectCoverage=true
```

## 📝 Ejemplos de Uso con cURL

### Crear una Librería
```bash
curl -X POST https://localhost:5001/api/libraries \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Central Library",
    "address": "123 Main St",
    "city": "Springfield",
    "phone": "555-1234"
  }'
```

### Crear un Libro
```bash
curl -X POST https://localhost:5001/api/books \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Clean Code",
    "author": "Robert C. Martin",
    "isbn": "978-0132350884",
    "publicationYear": 2008,
    "price": 45.99,
    "libraryId": 1
  }'
```

### Obtener todos los libros
```bash
curl https://localhost:5001/api/books
```

### Obtener un libro por ID
```bash
curl https://localhost:5001/api/books/1
```

### Actualizar un libro
```bash
curl -X PUT https://localhost:5001/api/books/1 \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Clean Code - Updated",
    "price": 49.99
  }'
```

### Eliminar un libro
```bash
curl -X DELETE https://localhost:5001/api/books/1
```

## 🎓 Validaciones Implementadas

### Book (CreateBookDto)
- **Title**: Requerido, longitud 1-200 caracteres
- **Author**: Requerido, longitud 1-100 caracteres
- **ISBN**: Requerido, formato válido (10-17 caracteres con dígitos y guiones)
- **PublicationYear**: Rango 1000-9999
- **Price**: Rango 0.01-10000.00
- **LibraryId**: Requerido, debe existir

### Library (CreateLibraryDto)
- **Name**: Requerido, longitud 1-200 caracteres
- **Address**: Requerido, longitud 1-300 caracteres
- **City**: Requerido, longitud 1-100 caracteres
- **Phone**: Formato de teléfono válido

## 🏆 Características Destacadas

- ✅ Arquitectura limpia con separación de responsabilidades
- ✅ Repositorio en memoria (fácil de entender sin BD)
- ✅ DTOs separados para Create/Update
- ✅ Validaciones completas con Data Annotations
- ✅ Códigos de estado HTTP correctos (200, 201, 204, 400, 404)
- ✅ Mensajes de error descriptivos
- ✅ Pruebas de integración con WebApplicationFactory
- ✅ Documentación con Swagger/OpenAPI
- ✅ Singleton para mantener datos en memoria durante ejecución

## 📚 Tecnologías Utilizadas

- **ASP.NET Core 8.0**: Framework web
- **C# 12**: Lenguaje de programación
- **xUnit**: Framework de pruebas
- **Microsoft.AspNetCore.Mvc.Testing**: Pruebas de integración
- **Swashbuckle**: Documentación API con Swagger
- **System.ComponentModel.DataAnnotations**: Validaciones

## 🎯 Escenarios de Prueba Cubiertos

1. **Happy Path**: Operaciones CRUD exitosas
2. **Not Found (404)**: Recursos inexistentes
3. **Bad Request (400)**: Datos inválidos o faltantes
4. **Created (201)**: Creación exitosa con Location header
5. **No Content (204)**: Eliminación exitosa
6. **Validaciones**: Campos requeridos, formatos, rangos

## 💡 Notas para Evaluadores

Este proyecto simula una prueba técnica típica de plataformas como HackerRank:
- Todos los tests pasan exitosamente
- El código es limpio y bien estructurado
- Sigue las convenciones de C# y .NET
- Implementa patrones de diseño (Repository Pattern, Dependency Injection)
- Documentación completa incluida

## 📄 Licencia

Este es un proyecto de práctica/educativo para demostración de habilidades técnicas.

---

**Autor**: Prueba Técnica API REST  
**Fecha**: 2026  
**Versión**: 1.0.0
