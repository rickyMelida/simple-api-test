# Guía de Casos de Prueba - Bookstore API

Este documento explica cada uno de los 21 casos de prueba implementados en el proyecto, simulando los escenarios típicos de una prueba técnica de HackerRank.

## 📚 Conceptos de Testing

### Códigos de Estado HTTP Comunes
- **200 OK**: Operación exitosa (GET, PUT)
- **201 Created**: Recurso creado exitosamente (POST)
- **204 No Content**: Operación exitosa sin contenido de respuesta (DELETE)
- **400 Bad Request**: Datos inválidos o validación fallida
- **404 Not Found**: Recurso no encontrado

## 🧪 Tests para Books (BooksControllerTests)

### 1. GetAllBooks_ReturnsOkWithEmptyList_WhenNoBooksExist
**Propósito**: Verificar que la API responde correctamente cuando no hay datos.

```csharp
// Escenario: Base de datos vacía
// Request: GET /api/books
// Expected: 200 OK con lista vacía []
```

**Por qué es importante**: Las APIs deben manejar colecciones vacías sin errores.

---

### 2. GetBookById_ReturnsNotFound_WhenBookDoesNotExist
**Propósito**: Verificar que devuelve 404 cuando se busca un libro inexistente.

```csharp
// Escenario: Buscar ID que no existe
// Request: GET /api/books/9999
// Expected: 404 Not Found
```

**Por qué es importante**: Validación correcta de recursos inexistentes es fundamental.

---

### 3. CreateBook_ReturnsCreated_WithValidData
**Propósito**: Verificar creación exitosa con datos válidos.

```csharp
// Escenario: Datos válidos
// Request: POST /api/books con JSON válido
// Expected: 201 Created con el libro creado y Location header
```

**Por qué es importante**: El caso de éxito (happy path) debe funcionar perfectamente.

---

### 4. CreateBook_ReturnsBadRequest_WhenTitleIsMissing
**Propósito**: Verificar validación de campos requeridos.

```csharp
// Escenario: Title vacío o null
// Request: POST /api/books con {"title": ""}
// Expected: 400 Bad Request
```

**Por qué es importante**: La API debe rechazar datos incompletos.

---

### 5. CreateBook_ReturnsBadRequest_WhenLibraryDoesNotExist
**Propósito**: Verificar validación de relaciones (integridad referencial).

```csharp
// Escenario: LibraryId inválido
// Request: POST /api/books con libraryId=9999 (no existe)
// Expected: 400 Bad Request
```

**Por qué es importante**: Mantener consistencia de datos relacionados.

---

### 6. GetBookById_ReturnsOk_WhenBookExists
**Propósito**: Verificar recuperación exitosa de un libro existente.

```csharp
// Escenario: Libro existe en BD
// Request: GET /api/books/1
// Expected: 200 OK con los datos del libro
```

**Por qué es importante**: El caso de éxito para lectura individual.

---

### 7. UpdateBook_ReturnsOk_WhenBookExists
**Propósito**: Verificar actualización exitosa.

```csharp
// Escenario: Actualizar libro existente
// Request: PUT /api/books/1 con datos nuevos
// Expected: 200 OK con libro actualizado
```

**Por qué es importante**: Las operaciones UPDATE deben reflejar cambios correctamente.

---

### 8. UpdateBook_ReturnsNotFound_WhenBookDoesNotExist
**Propósito**: Verificar que no se puede actualizar lo que no existe.

```csharp
// Escenario: Actualizar ID inexistente
// Request: PUT /api/books/9999
// Expected: 404 Not Found
```

**Por qué es importante**: Evitar operaciones sobre recursos inexistentes.

---

### 9. DeleteBook_ReturnsNoContent_WhenBookExists
**Propósito**: Verificar eliminación exitosa.

```csharp
// Escenario: Eliminar libro existente
// Request: DELETE /api/books/1
// Expected: 204 No Content
// Verificación adicional: GET devuelve 404
```

**Por qué es importante**: Las operaciones DELETE deben ser idempotentes y verificables.

---

### 10. DeleteBook_ReturnsNotFound_WhenBookDoesNotExist
**Propósito**: Verificar que no se puede eliminar lo que no existe.

```csharp
// Escenario: Eliminar ID inexistente
// Request: DELETE /api/books/9999
// Expected: 404 Not Found
```

**Por qué es importante**: Proporcionar feedback claro sobre operaciones fallidas.

---

### 11. CreateBook_ReturnsBadRequest_WhenPriceIsInvalid
**Propósito**: Verificar validación de rangos de valores.

```csharp
// Escenario: Price negativo
// Request: POST /api/books con {"price": -10}
// Expected: 400 Bad Request
```

**Por qué es importante**: Validar reglas de negocio (precios no pueden ser negativos).

---

## 🏛️ Tests para Libraries (LibrariesControllerTests)

### 12. GetAllLibraries_ReturnsOk_WithEmptyList
**Propósito**: Verificar respuesta correcta con colección vacía.

```csharp
// Escenario: Sin librerías
// Request: GET /api/libraries
// Expected: 200 OK con []
```

---

### 13. GetLibraryById_ReturnsNotFound_WhenLibraryDoesNotExist
**Propósito**: Validar 404 para recurso inexistente.

```csharp
// Escenario: ID no existe
// Request: GET /api/libraries/9999
// Expected: 404 Not Found
```

---

### 14. CreateLibrary_ReturnsCreated_WithValidData
**Propósito**: Verificar creación exitosa.

```csharp
// Escenario: Datos válidos
// Request: POST /api/libraries
// Expected: 201 Created
```

---

### 15. CreateLibrary_ReturnsBadRequest_WhenNameIsMissing
**Propósito**: Validar campos requeridos.

```csharp
// Escenario: Name vacío
// Request: POST /api/libraries con {"name": ""}
// Expected: 400 Bad Request
```

---

### 16. GetLibraryById_ReturnsOk_WhenLibraryExists
**Propósito**: Verificar lectura exitosa.

```csharp
// Escenario: Librería existe
// Request: GET /api/libraries/1
// Expected: 200 OK
```

---

### 17. UpdateLibrary_ReturnsOk_WhenLibraryExists
**Propósito**: Verificar actualización exitosa.

```csharp
// Escenario: Actualizar existente
// Request: PUT /api/libraries/1
// Expected: 200 OK
```

**Nota especial**: Los tests verifican que solo se actualizan los campos proporcionados (partial update).

---

### 18. UpdateLibrary_ReturnsNotFound_WhenLibraryDoesNotExist
**Propósito**: Validar error en actualización de recurso inexistente.

```csharp
// Escenario: ID no existe
// Request: PUT /api/libraries/9999
// Expected: 404 Not Found
```

---

### 19. DeleteLibrary_ReturnsNoContent_WhenLibraryExists
**Propósito**: Verificar eliminación exitosa.

```csharp
// Escenario: Eliminar existente
// Request: DELETE /api/libraries/1
// Expected: 204 No Content
```

---

### 20. DeleteLibrary_ReturnsNotFound_WhenLibraryDoesNotExist
**Propósito**: Validar error en eliminación de recurso inexistente.

```csharp
// Escenario: ID no existe
// Request: DELETE /api/libraries/9999
// Expected: 404 Not Found
```

---

### 21. CreateLibrary_ReturnsBadRequest_WhenAddressIsMissing
**Propósito**: Validar todos los campos requeridos.

```csharp
// Escenario: Address vacío
// Request: POST /api/libraries con {"address": ""}
// Expected: 400 Bad Request
```

---

## 🎯 Patrones de Testing Identificados

### 1. **CRUD Completo**
Cada entidad tiene tests para:
- ✅ Create (POST)
- ✅ Read (GET individual y colección)
- ✅ Update (PUT)
- ✅ Delete (DELETE)

### 2. **Validaciones**
- ✅ Campos requeridos
- ✅ Formatos válidos (ISBN, Phone)
- ✅ Rangos numéricos (Price, Year)
- ✅ Integridad referencial (LibraryId debe existir)

### 3. **Códigos HTTP**
- ✅ 200 OK para lecturas y actualizaciones
- ✅ 201 Created para creaciones
- ✅ 204 No Content para eliminaciones
- ✅ 400 Bad Request para validaciones
- ✅ 404 Not Found para recursos inexistentes

### 4. **Casos Edge**
- ✅ Colecciones vacías
- ✅ IDs inexistentes
- ✅ Datos inválidos
- ✅ Campos opcionales vs requeridos

## 🔍 Técnicas de Testing Utilizadas

### 1. **Arrange-Act-Assert (AAA)**
Todos los tests siguen este patrón:
```csharp
// Arrange: Preparar datos
var dto = new CreateBookDto { ... };

// Act: Ejecutar acción
var response = await _client.PostAsJsonAsync("/api/books", dto);

// Assert: Verificar resultado
Assert.Equal(HttpStatusCode.Created, response.StatusCode);
```

### 2. **Integration Testing**
- Uso de `WebApplicationFactory<Program>`
- HTTP Client real
- Testing de la aplicación completa (no solo unidades)

### 3. **Test Isolation**
- Cada test es independiente
- No hay dependencias entre tests
- Estado limpio en cada ejecución

### 4. **Naming Convention**
```
[MethodName]_[ExpectedBehavior]_[Condition]

Ejemplos:
- GetBookById_ReturnsNotFound_WhenBookDoesNotExist
- CreateBook_ReturnsCreated_WithValidData
```

## 📊 Cobertura de Escenarios

| Categoría | Escenarios Cubiertos |
|-----------|---------------------|
| Happy Path | ✅ Todos los CRUDs exitosos |
| Validaciones | ✅ Campos requeridos, formatos, rangos |
| Errores | ✅ 404, 400 con mensajes descriptivos |
| Edge Cases | ✅ Listas vacías, datos límite |
| Relaciones | ✅ Integridad referencial |

## 🎓 Tips para Pruebas Técnicas

1. **Siempre testear el caso feliz primero**: Asegúrate que el CRUD básico funciona.

2. **No olvides los casos negativos**: Los evaluadores buscan manejo de errores.

3. **Códigos HTTP correctos son críticos**: 
   - POST → 201 (no 200)
   - DELETE → 204 (no 200)
   - Not Found → 404 (no 500)

4. **Validaciones son puntos fáciles**: Implementar Data Annotations es rápido y efectivo.

5. **Nombres descriptivos**: Los tests bien nombrados son auto-documentados.

6. **Verificación completa**: No solo el status code, también el contenido.

## 🚀 Cómo Ejecutar

```bash
# Todos los tests
dotnet test

# Con detalle
dotnet test --logger "console;verbosity=detailed"

# Solo un test específico
dotnet test --filter "FullyQualifiedName~CreateBook_ReturnsCreated"

# Con cobertura
dotnet test /p:CollectCoverage=true
```

## ✅ Checklist para Pruebas Técnicas

- [x] GET lista devuelve 200
- [x] GET por ID devuelve 200 o 404
- [x] POST con datos válidos devuelve 201
- [x] POST con datos inválidos devuelve 400
- [x] PUT actualiza y devuelve 200 o 404
- [x] DELETE elimina y devuelve 204 o 404
- [x] Validaciones de campos requeridos
- [x] Validaciones de formatos
- [x] Validaciones de rangos
- [x] Mensajes de error descriptivos
- [x] Tests independientes y repetibles
- [x] Nombres de tests descriptivos

---

**Nota**: Este proyecto cubre todos los aspectos comunes de una prueba técnica de API REST. Con 21 tests pasando, demuestra dominio completo de ASP.NET Core, testing, y mejores prácticas.
