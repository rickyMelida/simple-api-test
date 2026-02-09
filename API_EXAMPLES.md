# Ejemplos de Requests y Responses - Bookstore API

Este documento contiene ejemplos prácticos de todas las operaciones de la API.

## 📚 BOOKS Endpoints

### 1. GET /api/books - Obtener todos los libros

**Request:**
```http
GET /api/books HTTP/1.1
Host: localhost:5001
```

**Response 200 OK:**
```json
[
  {
    "id": 1,
    "title": "Clean Code",
    "author": "Robert C. Martin",
    "isbn": "978-0132350884",
    "publicationYear": 2008,
    "price": 45.99,
    "libraryId": 1
  },
  {
    "id": 2,
    "title": "The Pragmatic Programmer",
    "author": "Andrew Hunt",
    "isbn": "978-0201616224",
    "publicationYear": 1999,
    "price": 39.99,
    "libraryId": 1
  }
]
```

**Response 200 OK (lista vacía):**
```json
[]
```

---

### 2. GET /api/books/{id} - Obtener un libro por ID

**Request:**
```http
GET /api/books/1 HTTP/1.1
Host: localhost:5001
```

**Response 200 OK:**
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

**Response 404 Not Found:**
```json
{
  "message": "Book with ID 999 not found"
}
```

---

### 3. POST /api/books - Crear un nuevo libro

**Request:**
```http
POST /api/books HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "title": "Design Patterns",
  "author": "Gang of Four",
  "isbn": "978-0201633610",
  "publicationYear": 1994,
  "price": 54.99,
  "libraryId": 1
}
```

**Response 201 Created:**
```http
HTTP/1.1 201 Created
Location: /api/books/3
Content-Type: application/json

{
  "id": 3,
  "title": "Design Patterns",
  "author": "Gang of Four",
  "isbn": "978-0201633610",
  "publicationYear": 1994,
  "price": 54.99,
  "libraryId": 1
}
```

**Response 400 Bad Request (campo requerido faltante):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": [
      "Title is required"
    ]
  }
}
```

**Response 400 Bad Request (librería no existe):**
```json
{
  "message": "Library with ID 999 does not exist"
}
```

**Response 400 Bad Request (precio inválido):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Price": [
      "Price must be between 0.01 and 10000"
    ]
  }
}
```

---

### 4. PUT /api/books/{id} - Actualizar un libro

**Request (actualización completa):**
```http
PUT /api/books/1 HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "title": "Clean Code - Updated Edition",
  "author": "Robert C. Martin",
  "isbn": "978-0132350884",
  "publicationYear": 2008,
  "price": 49.99,
  "libraryId": 1
}
```

**Request (actualización parcial - solo algunos campos):**
```http
PUT /api/books/1 HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "title": "Clean Code - Updated Edition",
  "price": 49.99
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "title": "Clean Code - Updated Edition",
  "author": "Robert C. Martin",
  "isbn": "978-0132350884",
  "publicationYear": 2008,
  "price": 49.99,
  "libraryId": 1
}
```

**Response 404 Not Found:**
```json
{
  "message": "Book with ID 999 not found"
}
```

---

### 5. DELETE /api/books/{id} - Eliminar un libro

**Request:**
```http
DELETE /api/books/1 HTTP/1.1
Host: localhost:5001
```

**Response 204 No Content:**
```http
HTTP/1.1 204 No Content
```

**Response 404 Not Found:**
```json
{
  "message": "Book with ID 999 not found"
}
```

---

## 🏛️ LIBRARIES Endpoints

### 1. GET /api/libraries - Obtener todas las librerías

**Request:**
```http
GET /api/libraries HTTP/1.1
Host: localhost:5001
```

**Response 200 OK:**
```json
[
  {
    "id": 1,
    "name": "Central Library",
    "address": "123 Main Street",
    "city": "Springfield",
    "phone": "555-1234"
  },
  {
    "id": 2,
    "name": "Tech Library",
    "address": "456 Tech Avenue",
    "city": "Silicon Valley",
    "phone": "555-5678"
  }
]
```

---

### 2. GET /api/libraries/{id} - Obtener una librería por ID

**Request:**
```http
GET /api/libraries/1 HTTP/1.1
Host: localhost:5001
```

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Central Library",
  "address": "123 Main Street",
  "city": "Springfield",
  "phone": "555-1234"
}
```

**Response 404 Not Found:**
```json
{
  "message": "Library with ID 999 not found"
}
```

---

### 3. POST /api/libraries - Crear una nueva librería

**Request:**
```http
POST /api/libraries HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "name": "University Library",
  "address": "789 Campus Drive",
  "city": "Boston",
  "phone": "555-9999"
}
```

**Response 201 Created:**
```http
HTTP/1.1 201 Created
Location: /api/libraries/3
Content-Type: application/json

{
  "id": 3,
  "name": "University Library",
  "address": "789 Campus Drive",
  "city": "Boston",
  "phone": "555-9999"
}
```

**Response 400 Bad Request:**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": [
      "Name is required"
    ],
    "Address": [
      "Address is required"
    ]
  }
}
```

---

### 4. PUT /api/libraries/{id} - Actualizar una librería

**Request:**
```http
PUT /api/libraries/1 HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "name": "Central Library - Main Branch",
  "city": "New Springfield"
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Central Library - Main Branch",
  "address": "123 Main Street",
  "city": "New Springfield",
  "phone": "555-1234"
}
```

**Response 404 Not Found:**
```json
{
  "message": "Library with ID 999 not found"
}
```

---

### 5. DELETE /api/libraries/{id} - Eliminar una librería

**Request:**
```http
DELETE /api/libraries/1 HTTP/1.1
Host: localhost:5001
```

**Response 204 No Content:**
```http
HTTP/1.1 204 No Content
```

**Response 404 Not Found:**
```json
{
  "message": "Library with ID 999 not found"
}
```

---

## 🧪 Ejemplos para Testing Manual

### Secuencia Completa de Pruebas

#### 1. Crear una librería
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

#### 2. Verificar que se creó
```bash
curl https://localhost:5001/api/libraries/1
```

#### 3. Crear un libro asociado a la librería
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

#### 4. Listar todos los libros
```bash
curl https://localhost:5001/api/books
```

#### 5. Actualizar el libro
```bash
curl -X PUT https://localhost:5001/api/books/1 \
  -H "Content-Type: application/json" \
  -d '{
    "price": 39.99
  }'
```

#### 6. Verificar actualización
```bash
curl https://localhost:5001/api/books/1
```

#### 7. Intentar crear libro con librería inexistente (debe fallar)
```bash
curl -X POST https://localhost:5001/api/books \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Test Book",
    "author": "Test Author",
    "isbn": "123-4567890",
    "publicationYear": 2024,
    "price": 29.99,
    "libraryId": 9999
  }'
# Debe retornar 400 Bad Request
```

#### 8. Intentar obtener libro inexistente (debe fallar)
```bash
curl https://localhost:5001/api/books/9999
# Debe retornar 404 Not Found
```

#### 9. Eliminar el libro
```bash
curl -X DELETE https://localhost:5001/api/books/1
# Debe retornar 204 No Content
```

#### 10. Verificar eliminación
```bash
curl https://localhost:5001/api/books/1
# Debe retornar 404 Not Found
```

---

## 🔍 Validaciones Detalladas

### Book Validations

| Campo | Validación | Mensaje de Error |
|-------|-----------|------------------|
| Title | Required, 1-200 chars | "Title is required" |
| Author | Required, 1-100 chars | "Author is required" |
| ISBN | Required, format `[\d-]{10,17}` | "Invalid ISBN format" |
| PublicationYear | Range 1000-9999 | "Invalid publication year" |
| Price | Range 0.01-10000 | "Price must be between 0.01 and 10000" |
| LibraryId | Required, must exist | "LibraryId is required" / "Library with ID X does not exist" |

### Library Validations

| Campo | Validación | Mensaje de Error |
|-------|-----------|------------------|
| Name | Required, 1-200 chars | "Name is required" |
| Address | Required, 1-300 chars | "Address is required" |
| City | Required, 1-100 chars | "City is required" |
| Phone | Phone format | "Invalid phone number" |

---

## 📊 Tabla de Códigos de Estado

| Operación | Éxito | Error |
|-----------|-------|-------|
| GET lista | 200 OK | - |
| GET por ID | 200 OK | 404 Not Found |
| POST | 201 Created | 400 Bad Request |
| PUT | 200 OK | 404 Not Found, 400 Bad Request |
| DELETE | 204 No Content | 404 Not Found |

---

## 🎯 Casos de Prueba Rápidos

### Happy Path (Todo funciona)
```bash
# 1. Crear librería → 201
# 2. Crear libro → 201
# 3. Obtener libro → 200
# 4. Actualizar libro → 200
# 5. Eliminar libro → 204
```

### Error Path (Validaciones)
```bash
# 1. Crear libro sin título → 400
# 2. Crear libro con precio negativo → 400
# 3. Crear libro con librería inexistente → 400
# 4. Obtener libro inexistente → 404
# 5. Actualizar libro inexistente → 404
# 6. Eliminar libro inexistente → 404
```

---

## 💡 Tips para Testing Manual

1. **Usa Swagger UI**: Disponible en `https://localhost:5001/swagger`
2. **Usa Postman**: Importa la colección desde Swagger
3. **Verifica Location header**: En respuestas 201
4. **Revisa mensajes de error**: Deben ser descriptivos
5. **Prueba actualizaciones parciales**: Solo envía campos a actualizar

---

**Nota**: Todos estos ejemplos están validados y funcionan con la implementación del proyecto. Puedes usarlos como referencia para crear tus propias pruebas.
