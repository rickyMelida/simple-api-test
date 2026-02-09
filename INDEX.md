# 📚 Índice de Documentación - Bookstore API Challenge

## 🎯 ¿Por dónde empezar?

### Si es tu primera vez:
1. 👉 **[GETTING_STARTED.md](GETTING_STARTED.md)** - Estado actual y visión general
2. 👉 **[CHALLENGE.md](CHALLENGE.md)** - Requisitos detallados (¡IMPRESCINDIBLE!)
3. Implementar los 4 archivos
4. Ejecutar `dotnet test` hasta que pasen todos

---

## 📖 Documentación Disponible

### 🚀 Para Empezar
| Archivo | Descripción | ¿Cuándo leer? |
|---------|-------------|---------------|
| **[GETTING_STARTED.md](GETTING_STARTED.md)** | Estado del proyecto y qué falta | **LEER PRIMERO** |
| **[README.md](README.md)** | Visión general y guía rápida | Después de Getting Started |
| **[CHALLENGE.md](CHALLENGE.md)** | Requisitos detallados + tips | **ANTES DE PROGRAMAR** |

### 📚 Para Entender la Prueba
| Archivo | Descripción | ¿Cuándo leer? |
|---------|-------------|---------------|
| [TESTING_GUIDE.md](TESTING_GUIDE.md) | Explicación de los 21 tests | Al implementar |
| [API_EXAMPLES.md](API_EXAMPLES.md) | Ejemplos de requests/responses | Cuando tengas dudas |

### ⚡ Referencias Rápidas
| Archivo | Descripción | ¿Cuándo leer? |
|---------|-------------|---------------|
| [QUICKSTART.md](QUICKSTART.md) | Comandos básicos | Cuando ya terminaste |
| [SUMMARY.md](SUMMARY.md) | Resumen ejecutivo del proyecto | Para mostrar a otros |

---

## 🎓 Flujo de Trabajo Recomendado

```
1. GETTING_STARTED.md  →  Entender el estado actual
   ↓
2. CHALLENGE.md        →  Leer requisitos completos
   ↓
3. Implementar código  →  4 archivos (.cs)
   ↓
4. dotnet test         →  Verificar progreso
   ↓
5. TESTING_GUIDE.md    →  Si un test falla
   ↓
6. API_EXAMPLES.md     →  Si no entiendes la respuesta esperada
   ↓
7. Repetir 3-6         →  Hasta 21/21 tests passing ✅
```

---

## 🗂️ Estructura del Proyecto

```
simple-api-test/
│
├── 📘 DOCUMENTACIÓN (Léeme en orden)
│   ├── GETTING_STARTED.md   ← 1️⃣ EMPIEZA AQUÍ
│   ├── README.md             ← 2️⃣ Visión general
│   ├── CHALLENGE.md          ← 3️⃣ REQUISITOS (¡importante!)
│   ├── TESTING_GUIDE.md      ← Referencia de tests
│   ├── API_EXAMPLES.md       ← Ejemplos de uso
│   ├── QUICKSTART.md         ← Comandos rápidos
│   ├── SUMMARY.md            ← Resumen ejecutivo
│   └── INDEX.md              ← Este archivo
│
├── 🔨 TU TRABAJO (4 archivos a implementar)
│   └── BookstoreApi/
│       ├── Repositories/
│       │   ├── BookRepository.cs        ← ⚠️ TODO
│       │   └── LibraryRepository.cs     ← ⚠️ TODO
│       └── Controllers/
│           ├── BooksController.cs       ← ⚠️ TODO
│           └── LibrariesController.cs   ← ⚠️ TODO
│
├── ✅ YA IMPLEMENTADO (NO modificar)
│   ├── BookstoreApi/
│   │   ├── Models/              ← Book.cs, Library.cs
│   │   ├── DTOs/                ← CreateBookDto, etc.
│   │   └── Repositories/        ← Interfaces
│   └── BookstoreApi.Tests/      ← 21 tests completos
│
└── 📦 CONFIGURACIÓN
    ├── BookstoreApi.sln         ← Solución
    ├── .gitignore               ← Git ignore
    └── .vscode/                 ← Configuración VS Code
```

---

## 🎯 Archivos Clave por Tarea

### Para Entender QUÉ Implementar
- **[CHALLENGE.md](CHALLENGE.md)** - Especificación completa
- **[TESTING_GUIDE.md](TESTING_GUIDE.md)** - Qué valida cada test

### Para Entender CÓMO Implementar
- **[CHALLENGE.md](CHALLENGE.md)** - Tips y ejemplos de código
- **[API_EXAMPLES.md](API_EXAMPLES.md)** - Respuestas HTTP esperadas

### Para Verificar tu Progreso
```bash
dotnet test
# Objetivo: 21/21 tests passing ✅
```

---

## 💡 Tips Rápidos

### Orden de Lectura Mínimo
```
1. GETTING_STARTED.md (5 min)
2. CHALLENGE.md (15 min)
3. ¡Empieza a programar!
```

### Durante la Implementación
- Consulta [CHALLENGE.md](CHALLENGE.md) para requisitos específicos
- Consulta [API_EXAMPLES.md](API_EXAMPLES.md) si no entiendes una respuesta
- Consulta [TESTING_GUIDE.md](TESTING_GUIDE.md) si un test falla

### Comandos Esenciales
```bash
dotnet build                              # Compilar
dotnet test                               # Ejecutar tests
dotnet test --verbosity detailed          # Ver errores detallados
dotnet test --filter "NombreDelTest"      # Ejecutar un test específico
```

---

## 📊 Códigos HTTP Requeridos

| Endpoint | Éxito | Error |
|----------|-------|-------|
| GET `/api/books` | 200 OK | - |
| GET `/api/books/{id}` | 200 OK | 404 Not Found |
| POST `/api/books` | **201 Created** | 400 Bad Request |
| PUT `/api/books/{id}` | 200 OK | 404 / 400 |
| DELETE `/api/books/{id}` | **204 No Content** | 404 Not Found |

*(Mismos códigos para `/api/libraries`)*

---

## ✅ Checklist de Progreso

### Antes de Empezar
- [ ] Leí [GETTING_STARTED.md](GETTING_STARTED.md)
- [ ] Leí [CHALLENGE.md](CHALLENGE.md) completo
- [ ] Entiendo qué debo implementar
- [ ] `dotnet build` funciona
- [ ] `dotnet test` muestra 21 tests (aunque fallen)

### Durante la Implementación
- [ ] BookRepository.cs implementado
- [ ] LibraryRepository.cs implementado
- [ ] BooksController.cs implementado
- [ ] LibrariesController.cs implementado
- [ ] `dotnet build` sin errores

### Verificación Final
- [ ] `dotnet test` → 21/21 passing ✅
- [ ] Revisé mi código
- [ ] (Opcional) Probé con Swagger

---

## 🆘 Si Necesitas Ayuda

### Test Falla
1. Ejecuta: `dotnet test --verbosity detailed`
2. Lee el mensaje de error
3. Consulta [TESTING_GUIDE.md](TESTING_GUIDE.md) para ese test
4. Verifica tu implementación contra [CHALLENGE.md](CHALLENGE.md)

### No Entiendes un Requisito
1. Lee [CHALLENGE.md](CHALLENGE.md) - sección del método específico
2. Revisa [API_EXAMPLES.md](API_EXAMPLES.md) - ver ejemplo de respuesta
3. Revisa los comentarios `// TODO:` en el código

### Error de Compilación
1. Lee el mensaje de error del compilador
2. Verifica la sintaxis de C#
3. Asegúrate de usar `async/await` correctamente

---

## 🎯 Objetivo Final

```
✅ 21/21 tests passing
✅ Código compilando sin errores
✅ Implementación correcta de códigos HTTP
✅ Validaciones funcionando
```

---

## 🚀 ¡Empezar Ahora!

### Paso 1
Abre: **[GETTING_STARTED.md](GETTING_STARTED.md)**

### Paso 2
Abre: **[CHALLENGE.md](CHALLENGE.md)**

### Paso 3
¡Programa los 4 archivos!

### Paso 4
```bash
dotnet test
# Objetivo: Ver "21 tests passed" ✅
```

---

## 📞 Información del Proyecto

- **Tipo**: Prueba técnica de programación
- **Tecnología**: ASP.NET Core 8.0 + C#
- **Patrón**: REST API con Repository Pattern
- **Testing**: xUnit con 21 tests de integración
- **Tiempo estimado**: 85-120 minutos
- **Dificultad**: Intermedio

---

## 📝 Notas Finales

- **NO modifiques** los tests, modelos, DTOs ni interfaces
- **SÍ implementa** los 4 archivos marcados con `⚠️ TODO`
- **Usa** los comentarios `// TODO:` como guía
- **Consulta** la documentación cuando tengas dudas
- **Ejecuta** `dotnet test` frecuentemente para ver tu progreso

---

**¿Listo?** → Empieza con [GETTING_STARTED.md](GETTING_STARTED.md)

**¡Buena suerte! 💪**
