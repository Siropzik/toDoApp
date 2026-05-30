# Premium To-Do Application

A modern, full-stack To-Do Application designed with a premium, responsive user interface and a robust 4-layer .NET architecture. 

---

## 🚀 Key Features

*   **Secure Authentication**: JWT-based authentication coupled with a secure Refresh Token mechanism.
*   **Task Management**: Create, view, update titles, toggle completion status, and delete tasks.
*   **Advanced Task Filtering & Pagination**: Search queries, category filters, page size customization, and multiple sorting options (by creation date, due date, or title).
*   **Global Statistics**: Real-time dashboard stats showing Completed, Pending, and overall Progress percentage computed globally on the server.
*   **Category Management**: Create, rename, and delete categories with automated database cascade handling.
*   **Premium UX/UI**: Clean dark-mode glassmorphic aesthetics, interactive hover effects, smooth transitions, and instant toast notifications.

---

## 🛠️ Technology Stack

### Backend
*   **.NET 8 (C#)**: Core platform framework.
*   **ASP.NET Core Web API**: Exposing RESTful endpoints.
*   **Entity Framework Core**: Object-Relational Mapper (ORM).
*   **Microsoft SQL Server**: Relational database storage.
*   **AutoMapper**: Object-to-object mapping for DTOs.
*   **FluentValidation**: Model state validation.

### Frontend
*   **Angular 18**: Modern client framework using Standalone Components and Signals.
*   **RxJS**: Reactive programming for async HTTP data streams.
*   **Vanilla CSS**: Premium bespoke responsive layouts with CSS variables.

---

## 🏗️ Architecture Design (4-Layer Backend)

The backend follows a clean, 4-layer decoupled architecture to ensure separation of concerns, testability, and maintainability:

```mermaid
graph TD
    Client[Angular Client] --> API[1. API Layer: ToDo.API]
    API --> Services[2. Services Layer: ToDo.Services]
    Services --> Core[3. Core Layer: ToDo.Core]
    Services --> Data[4. Data Layer: ToDo.Data]
    Data --> DB[(SQL Server)]
```

### 1. API Layer (`ToDo.API`)
*   Contains controllers (`TasksController`, `CategoriesController`, `AuthController`) exposing endpoints to the frontend.
*   Configures JWT Authentication, Swagger OpenAPI, and Middlewares (e.g., global exception handling, validation).

### 2. Services Layer (`ToDo.Services`)
*   Contains business logic implementations (`TaskService`, `CategoryService`, `AuthService`).
*   Coordinates operations across repository interfaces, map entities to DTOs, and applies business rules.

### 3. Data Layer (`ToDo.Data`)
*   Encapsulates data access using EF Core.
*   Implements the Repository and Unit of Work patterns (`UnitOfWork`, `TaskRepository`, `GenericRepository`).
*   Holds DB migrations and the EF `AppDbContext`.

### 4. Core Layer (`ToDo.Core`)
*   The system's core representing domain models and entities (`User`, `TaskItem`, `Category`, `RefreshToken`).
*   Declares core interfaces (`ITaskService`, `IUnitOfWork`, etc.), Data Transfer Objects (DTOs), and custom application exceptions.

---

## ⚙️ Getting Started

### Prerequisites
*   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   [Node.js (LTS)](https://nodejs.org/)
*   [SQL Server LocalDB / Express / Docker SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)

### 1. Backend Setup
1.  Navigate to the project root directory.
2.  Update the database connection string in `ToDo.API/appsettings.json` if needed:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ToDoAppDb;Trusted_Connection=True;MultipleActiveResultSets=true"
    }
    ```
3.  Apply EF Core migrations to initialize the database schema:
    ```bash
    dotnet ef database update --project ToDo.Data --startup-project ToDo.API
    ```
4.  Run the backend API server:
    ```bash
    dotnet run --project ToDo.API --launch-profile http
    ```
    The API will start listening at `http://localhost:5062` and Swagger UI will be available at `http://localhost:5062/swagger`.

### 2. Frontend Setup
1.  Navigate to the `ToDo.Client` directory:
    ```bash
    cd ToDo.Client
    ```
2.  Install dependencies:
    ```bash
    npm install
    ```
3.  Launch the Angular development server:
    ```bash
    npm start
    ```
    Open `http://localhost:4200` in your web browser.

---

## 🔒 Security
Authentication is handled via JWT. Upon successful login, the server returns an Access Token (short-lived) and a Refresh Token (long-lived, saved in HTTP-Only cookies or returned in response). The Angular client uses a custom `auth.service.ts` to refresh the session automatically on expiry.
