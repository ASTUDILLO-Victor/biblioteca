# 📚 BibliotecaApp

Sistema de gestión de biblioteca digital construido con **Clean Architecture** en .NET, con transacciones reales (Unit of Work), autenticación JWT y control de préstamos con reglas de negocio complejas.

## ✨ Características principales

- 🏛️ **Clean Architecture**: Domain, Application, Infrastructure y API completamente desacoplados
- 🔄 **Unit of Work Pattern**: transacciones atómicas reales con Commit/Rollback
- 🔐 **JWT completo**: Access Token, Refresh Token, Blacklist, roles y permisos desde BD
- 📖 **Gestión de préstamos**: control de copias disponibles, límite de 3 préstamos activos por usuario
- 🔗 **Relación muchos a muchos**: un libro puede tener varios autores y viceversa
- 🐘 **PostgreSQL** con Entity Framework Core

## 🛠️ Stack tecnológico

| Tecnología | Uso |
|---|---|
| ASP.NET Core 10 | Framework web / API REST |
| Entity Framework Core | ORM |
| PostgreSQL | Base de datos |
| JWT Bearer | Autenticación y autorización por Policies |
| BCrypt.Net | Encriptación de contraseñas |
| Clean Architecture | Domain / Application / Infrastructure / API |
| Unit of Work | Transacciones atómicas |

## 📋 Funcionalidades

### Autenticación
- Registro con transacción atómica (usuario + rol se crean juntos o no se crea nada)
- Roles: **Admin**, **Bibliotecario**, **Lector**
- JWT con permisos embebidos en el token

### Gestión bibliotecaria
- CRUD de autores, categorías y libros
- Un libro puede tener múltiples autores (relación muchos a muchos)
- Control de copias disponibles por libro

### Préstamos
- Validación de copias disponibles antes de prestar
- Límite de 3 préstamos activos simultáneos por usuario
- Devolución con restauración automática de copias

## 🚀 Cómo ejecutarlo

### Requisitos
- .NET 10 SDK
- PostgreSQL

### Pasos

\`\`\`bash
git clone https://github.com/ASTUDILLO-Victor/BIBLIOTECAAPI.git
cd BIBLIOTECAAPI

# Configurar appsettings.Development.json con tu contraseña de PostgreSQL

cd BibliotecaApp.API
dotnet ef database update --project ../BibliotecaApp.Infrastructure
dotnet run
\`\`\`

Abre `http://localhost:PUERTO/swagger` para probar los endpoints.

## 📁 Estructura del proyecto

\`\`\`
BibliotecaApp/
├── BibliotecaApp.Domain/
│   ├── Entities/
│   └── Interfaces/
├── BibliotecaApp.Application/
│   ├── DTOs/
│   └── Services/
├── BibliotecaApp.Infrastructure/
│   ├── Data/
│   └── Repositories/
└── BibliotecaApp.API/
    ├── Controllers/
    └── Middleware/
\`\`\`

## 🔑 Endpoints principales

| Verbo | Endpoint | Acceso |
|---|---|---|
| POST | `/api/Auth/registro` | Público |
| POST | `/api/Auth/login` | Público |
| GET | `/api/Autores` | Público |
| POST | `/api/Autores` | gestionar_autores |
| GET | `/api/Libros` | Público |
| POST | `/api/Libros` | gestionar_libros |
| POST | `/api/Prestamos` | Autenticado |
| PUT | `/api/Prestamos/{id}/devolver` | Autenticado |

## 👤 Autor

**Victor Astudillo**
[GitHub](https://github.com/ASTUDILLO-Victor)
