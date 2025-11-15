# PersonDirectory API
Clean Architecture · CQRS · MediatR · EF Core · SQL Server · Domain‑Driven Design

The **PersonDirectory** project is a backend API built using **ASP.NET Core Web API**, following  
**Clean Architecture**, **CQRS**, and **Domain-Driven Design (DDD)** principles.

The system allows you to manage **persons**, their **phone numbers**, **relations**, **profile pictures**,  
and provides **search**, **filtering**, **pagination**, and **reporting** capabilities.

---

## 🧱 Solution Structure

```
src/
 ├── PersonDirectory.Api             → API Layer (Controllers, Middleware)
 ├── PersonDirectory.Application     → Application Layer (Commands, Queries, DTOs, Services)
 ├── PersonDirectory.Domain          → Domain Layer (Entities, ValueObjects, Exceptions)
 └── PersonDirectory.Infrastructure  → Infrastructure Layer (EF Core, DbContext, Repositories)
```

---

## 🧠 Architecture Overview

### Domain Layer
- Entities: `Person`, `PersonPhone`, `PersonRelation`, `City`
- Value Objects: `PersonalNumber`
- Domain Rules (encapsulated logic inside entities)
- Domain Exceptions

### Application Layer
- Command & Query Handlers using MediatR
- Application Services (`IPersonService`)
- DTOs (input/output models)
- Validation (FluentValidation)
- Pipeline Behaviors (Validation behavior)
- Pagination helpers (`PagedResult<T>`)

### Infrastructure Layer
- SQL Server database integration
- EF Core DbContext (`PersonDirectoryDbContext`)
- Fluent API configurations
- **Repository Pattern** (`IPersonRepository`, `IUnitOfWork`)
- File system storage (profile pictures)

### API Layer
- RESTful controllers
- Global Exception Middleware
- Localization Middleware (Accept-Language support)
- Swagger/OpenAPI documentation
- Static file serving (for uploaded images)

---

## 🧱 Repository Pattern — Why It Was Added

The project uses the **Repository + Unit of Work Pattern** to:

- Abstract EF Core persistence logic
- Improve testability (repositories can be mocked)
- Decouple domain/application logic from data access
- Provide clean interfaces (`IPersonRepository`)
- Centralize complex database queries
- Provide a consistent persistence boundary (`IUnitOfWork`)

This demonstrates strong architectural understanding, which is beneficial in senior-level interviews.

---

## 🛠️ Technologies Used

- **.NET 9 / ASP.NET Core Web API**
- **Entity Framework Core (SQL Server)**
- **MediatR (CQRS)**
- **FluentValidation**
- **Clean Architecture**
- **DDD patterns**
- **Swagger/OpenAPI**

---

## 🚀 Running the Project

### 1️⃣ Clone the repository

```bash
git clone https://github.com/your-username/PersonDirectory.git
cd PersonDirectory
```

### 2️⃣ Configure the database connection

Edit:

```
src/PersonDirectory.Api/appsettings.json
```

Add your SQL Server connection:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=PersonDirectory;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 3️⃣ Run the API

```bash
dotnet run --project src/PersonDirectory.Api
```

Database migrations are applied automatically on startup.

Swagger UI will be available at:

```
https://localhost:{port}/swagger
```

---

## 📸 File Uploads

Uploaded profile pictures are stored under:

```
wwwroot/uploads/persons/{Id}_{Guid}.ext
```

The API returns a relative path such as:

```
/uploads/persons/3_92b6e99a0a824cd2b456d32.jpg
```

---

## 📚 API Endpoints Overview

### Persons

#### Create
```
POST /api/persons
```

#### Get by Id
```
GET /api/persons/{id}
```

#### Update
```
PUT /api/persons/{id}
```

#### Delete
```
DELETE /api/persons/{id}
```

#### Upload Picture
```
POST /api/persons/{id}/picture
```

---

### Relations

#### Add Relation
```
POST /api/persons/{id}/relations
```

#### Remove Relation
```
DELETE /api/persons/{id}/relations
```

---

### Search & Filter
```
GET /api/persons?search=...&page=1&pageSize=20
```

Filters:
- firstName
- lastName
- personalNumber
- gender
- cityId
- paging

---

### Relations Report
```
GET /api/persons/report/relations
```

Example:

```json
[
  {
    "personId": 1,
    "fullName": "John Doe",
    "relations": [
      { "relationType": "Relative", "count": 2 },
      { "relationType": "Colleague", "count": 1 }
    ]
  }
]
```

---

## ⚠️ Error Handling

Handled globally through `ExceptionMiddleware`.

### Domain Error Example

```json
{
  "title": "Domain error",
  "status": 409,
  "code": "person.personalnumber.duplicate",
  "detail": "person.personalnumber.duplicate"
}
```

### Validation Error Example

```json
{
  "title": "Validation error",
  "status": 400,
  "errors": [
    { "field": "FirstName", "error": "Minimum 2 characters required" }
  ]
}
```

---