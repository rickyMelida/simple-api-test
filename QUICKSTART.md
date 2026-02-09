# 🚀 Quick Start Guide - Bookstore API

## ⚡ Inicio Rápido (5 minutos)

### 1️⃣ Verificar Requisitos
```bash
# Verificar que tienes .NET 8 instalado
dotnet --version
# Debe mostrar: 8.0.x o superior
```

### 2️⃣ Clonar/Navegar al Proyecto
```bash
cd c:\Users\ricardo.melida\Documents\dotnet-test\simple-api-test
```

### 3️⃣ Compilar
```bash
dotnet build
```
**Resultado esperado**: `Compilación realizado correctamente`

### 4️⃣ Ejecutar Tests
```bash
dotnet test
```
**Resultado esperado**: `21 pruebas correctas, 0 errores`

### 5️⃣ Ejecutar la API
```bash
cd BookstoreApi
dotnet run
```
**Resultado esperado**:
```
Now listening on: http://localhost:5000
Now listening on: https://localhost:5001
```

### 6️⃣ Abrir Swagger
Abre tu navegador en:
```
https://localhost:5001/swagger
```

---

## 🎯 Primera Prueba (2 minutos)

### Usando Swagger UI

1. **Crear una Librería**:
   - Expandir `POST /api/libraries`
   - Click en "Try it out"
   - Pegar este JSON:
   ```json
   {
     "name": "Central Library",
     "address": "123 Main St",
     "city": "Springfield",
     "phone": "555-1234"
   }
   ```
   - Click en "Execute"
   - ✅ Debe retornar `201 Created`

2. **Crear un Libro**:
   - Expandir `POST /api/books`
   - Click en "Try it out"
   - Pegar este JSON:
   ```json
   {
     "title": "Clean Code",
     "author": "Robert C. Martin",
     "isbn": "978-0132350884",
     "publicationYear": 2008,
     "price": 45.99,
     "libraryId": 1
   }
   ```
   - Click en "Execute"
   - ✅ Debe retornar `201 Created`

3. **Listar Libros**:
   - Expandir `GET /api/books`
   - Click en "Try it out"
   - Click en "Execute"
   - ✅ Debe retornar tu libro creado

---

## 💻 Usando cURL (Terminal)

### Windows PowerShell

```powershell
# 1. Crear Librería
$library = @{
    name = "Central Library"
    address = "123 Main St"
    city = "Springfield"
    phone = "555-1234"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/libraries" `
  -Method POST `
  -ContentType "application/json" `
  -Body $library `
  -SkipCertificateCheck

# 2. Crear Libro
$book = @{
    title = "Clean Code"
    author = "Robert C. Martin"
    isbn = "978-0132350884"
    publicationYear = 2008
    price = 45.99
    libraryId = 1
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/books" `
  -Method POST `
  -ContentType "application/json" `
  -Body $book `
  -SkipCertificateCheck

# 3. Listar Libros
Invoke-RestMethod -Uri "https://localhost:5001/api/books" `
  -SkipCertificateCheck
```

### Bash/Linux/Mac

```bash
# 1. Crear Librería
curl -k -X POST https://localhost:5001/api/libraries \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Central Library",
    "address": "123 Main St",
    "city": "Springfield",
    "phone": "555-1234"
  }'

# 2. Crear Libro
curl -k -X POST https://localhost:5001/api/books \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Clean Code",
    "author": "Robert C. Martin",
    "isbn": "978-0132350884",
    "publicationYear": 2008,
    "price": 45.99,
    "libraryId": 1
  }'

# 3. Listar Libros
curl -k https://localhost:5001/api/books
```

---

## 📝 Verificar Tests

```bash
# Ver todos los tests con detalle
dotnet test --logger "console;verbosity=detailed"

# Ver resumen
dotnet test --verbosity minimal

# Ejecutar un test específico
dotnet test --filter "DisplayName~CreateBook_ReturnsCreated"
```

**Resultado esperado**: Todos los 21 tests deben pasar ✅

---

## 🐛 Problemas Comunes

### Error: "No se puede encontrar 'dotnet'"
**Solución**: Instala .NET 8 SDK desde https://dotnet.microsoft.com/download

### Error: "El puerto está en uso"
**Solución**: Cambia el puerto en `BookstoreApi/Properties/launchSettings.json`

### Error: "Certificate not trusted"
**Solución**: 
```bash
dotnet dev-certs https --trust
```

### Tests fallan
**Solución**: 
```bash
dotnet clean
dotnet build
dotnet test
```

---

## 📚 Documentación Disponible

| Archivo | Descripción |
|---------|-------------|
| [README.md](README.md) | Documentación principal |
| [TESTING_GUIDE.md](TESTING_GUIDE.md) | Explicación de los 21 tests |
| [API_EXAMPLES.md](API_EXAMPLES.md) | Ejemplos de requests/responses |
| [SUMMARY.md](SUMMARY.md) | Resumen ejecutivo del proyecto |

---

## 🎓 Estructura de Aprendizaje

### Nivel 1: Básico (Ya completado)
✅ API REST funcional  
✅ CRUD básico  
✅ Tests pasando  

### Nivel 2: Explorar el código
📖 Leer [BooksController.cs](BookstoreApi/Controllers/BooksController.cs)  
📖 Leer [BooksControllerTests.cs](BookstoreApi.Tests/BooksControllerTests.cs)  
📖 Entender el patrón Repository  

### Nivel 3: Modificar
🔧 Agregar un nuevo campo a Book  
🔧 Crear un nuevo endpoint  
🔧 Agregar un nuevo test  

### Nivel 4: Extender
🚀 Agregar paginación  
🚀 Agregar filtros  
🚀 Agregar Entity Framework  

---

## 🎯 Checklist de Funcionalidad

Verifica que todo funciona:

- [ ] `dotnet build` - Compila sin errores
- [ ] `dotnet test` - 21 tests pasan
- [ ] `dotnet run` - API se ejecuta
- [ ] Swagger UI - Se abre en navegador
- [ ] POST /api/libraries - Crea librería (201)
- [ ] POST /api/books - Crea libro (201)
- [ ] GET /api/books - Lista libros (200)
- [ ] GET /api/books/{id} - Obtiene libro (200)
- [ ] PUT /api/books/{id} - Actualiza libro (200)
- [ ] DELETE /api/books/{id} - Elimina libro (204)
- [ ] GET /api/books/9999 - Retorna 404
- [ ] POST libro sin título - Retorna 400

---

## 🚀 Comandos Útiles

```bash
# Compilar solución completa
dotnet build

# Limpiar build
dotnet clean

# Restaurar paquetes
dotnet restore

# Ejecutar con watch (recarga automática)
cd BookstoreApi
dotnet watch run

# Ver estructura del proyecto
dotnet sln list

# Agregar nuevo paquete
dotnet add package [NombrePaquete]

# Ver información del proyecto
dotnet list package
```

---

## 📊 Métricas de Éxito

Al terminar el Quick Start, deberías tener:

✅ **Compilación exitosa** (0 errores)  
✅ **21 tests pasando** (100%)  
✅ **API ejecutándose** en localhost:5001  
✅ **Swagger funcionando** correctamente  
✅ **CRUD completo** verificado  

---

## 💡 Próximos Pasos

1. ✅ **Ya completado**: Proyecto funcional
2. 📖 **Lee la documentación**: Entiende la arquitectura
3. 🧪 **Experimenta**: Modifica endpoints y tests
4. 🚀 **Extiende**: Agrega nuevas funcionalidades
5. 🎓 **Aprende**: Estudia los patrones implementados

---

## 🎉 ¡Listo para Demostrar!

Este proyecto está **completamente funcional** y listo para:
- ✅ Presentaciones
- ✅ Entrevistas técnicas
- ✅ Portafolio
- ✅ Estudio y aprendizaje
- ✅ Base para proyectos reales

---

**Tiempo total de Quick Start**: ⏱️ ~5 minutos

**Estado del proyecto**: ✅ FUNCIONANDO AL 100%

**Tests**: ✅ 21/21 PASANDO

**Documentación**: ✅ COMPLETA

---

*¿Problemas? Revisa la sección de Problemas Comunes arriba*  
*¿Dudas técnicas? Consulta los archivos de documentación*
