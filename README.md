# UserAuth -- Full-Stack Authentication Application

A full-stack user authentication application built with **React**, **ASP.NET Core (C#)**, and **PostgreSQL**, all running inside Docker containers.

---

## Table of Contents

1. [Overview](#overview)
2. [Architecture](#architecture)
3. [Technology Stack](#technology-stack)
4. [Prerequisites](#prerequisites)
5. [Getting Started](#getting-started)
6. [Project Structure](#project-structure)
7. [API Documentation](#api-documentation)
8. [Frontend Pages](#frontend-pages)
9. [Authentication Flow](#authentication-flow)
10. [Testing](#testing)
11. [Build Script](#build-script)
12. [Configuration](#configuration)
13. [Design Decisions](#design-decisions)

---

## Overview

This application demonstrates a complete login and registration workflow for a web application. It consists of:

- A **React** single-page application that provides registration, login, and user profile pages.
- A **C# ASP.NET Core** Web API that handles user registration, authentication (JWT), and profile retrieval.
- A **PostgreSQL** database for persistent user storage.
- **Docker Compose** to orchestrate all services with a single command.

---

## Architecture

The solution follows **Clean Architecture** principles on the backend, separating concerns into distinct layers:

```
Frontend (React)
    |
    | HTTP (JSON)
    v
Nginx (reverse proxy)
    |
    | /api/* --> backend:5000
    v
API Layer (UserAuth.Api)
    |
    v
Application Layer (UserAuth.Application)
    |  - Business logic (AuthService)
    |  - DTOs and interfaces
    v
Domain Layer (UserAuth.Domain)
    |  - Entity definitions (User)
    v
Infrastructure Layer (UserAuth.Infrastructure)
    |  - EF Core DbContext
    |  - Repository implementations
    v
PostgreSQL Database
```

Each layer depends only on the layers beneath it, and the inner layers have no knowledge of the outer ones. Interfaces defined in the Application layer are implemented in the Infrastructure layer, following the Dependency Inversion Principle.

---

## Technology Stack

| Component     | Technology                              |
| ------------- | --------------------------------------- |
| Frontend      | React 18, React Router 6               |
| Backend       | ASP.NET Core 9 (C#), Entity Framework Core 9 |
| Database      | PostgreSQL 16                           |
| Auth          | JWT Bearer Tokens (HMAC-SHA256)         |
| Password Hash | BCrypt                                  |
| Containerisation | Docker, Docker Compose               |
| Testing       | xUnit, Moq, FluentAssertions           |
| Reverse Proxy | Nginx                                   |

---

## Prerequisites

- [Docker Desktop](https://docs.docker.com/get-started/get-docker/) (includes Docker Compose)
- **Optional** (for local development without Docker):
  - [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
  - [Node.js 20+](https://nodejs.org/)

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/<your-username>/Wonga-Dev-Assessment.git
cd Wonga-Dev-Assessment
```

### 2. Start the application

```bash
docker compose up --build
```

This command builds the Docker images and starts three containers:

| Service    | URL                          | Description                |
| ---------- | ---------------------------- | -------------------------- |
| Frontend   | http://localhost:3000         | React application (Nginx)  |
| API        | http://localhost:5000         | ASP.NET Core API           |
| Swagger UI | http://localhost:5000/swagger | Interactive API explorer   |
| PostgreSQL | localhost:5432               | Database (user: `postgres`, password: `postgres`) |

### 3. Use the application

1. Open http://localhost:3000 in your browser.
2. Click **Register** to create a new account.
3. After registration you are redirected to the **Sign In** page.
4. Log in with your credentials.
5. You will be taken to the **Profile** page showing your name and email.

### 4. Stop the application

```bash
docker compose down
```

To also remove the database volume:

```bash
docker compose down -v
```

---

## Project Structure

```
Wonga-Dev-Assessment/
|-- backend/
|   |-- src/
|   |   |-- UserAuth.Api/              # ASP.NET Core Web API (controllers, middleware, DI setup)
|   |   |-- UserAuth.Application/      # Business logic, DTOs, service interfaces
|   |   |-- UserAuth.Domain/           # Domain entities (User)
|   |   |-- UserAuth.Infrastructure/   # EF Core DbContext, repository implementations, migrations
|   |-- tests/
|   |   |-- UserAuth.UnitTests/        # Unit tests (AuthService, TokenService)
|   |   |-- UserAuth.IntegrationTests/ # Integration tests (full HTTP pipeline)
|   |-- Dockerfile
|   |-- UserAuth.sln
|
|-- frontend/
|   |-- public/                        # Static HTML shell
|   |-- src/
|   |   |-- components/                # Reusable UI components (ProtectedRoute)
|   |   |-- contexts/                  # React context providers (AuthContext)
|   |   |-- pages/                     # Page components (Login, Register, UserDetails)
|   |   |-- services/                  # API communication layer
|   |-- Dockerfile
|   |-- nginx.conf                     # Nginx reverse proxy config
|   |-- package.json
|
|-- docker-compose.yml                 # Orchestrates all services
|-- build.ps1                          # Build script (Windows PowerShell)
|-- build.sh                           # Build script (Linux / macOS)
|-- .gitignore
|-- README.md
```

---

## API Documentation

### Base URL

When running via Docker Compose the API is at `http://localhost:5000`.

### Endpoints

#### POST /api/auth/register

Registers a new user account.

**Request body:**

```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "password": "SecurePassword123"
}
```

**Success response (201 Created):**

```json
{
  "id": "d4e5f6a7-...",
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "createdAt": "2026-02-24T10:30:00Z"
}
```

**Error responses:**

| Status | Condition                   |
| ------ | --------------------------- |
| 400    | Validation failure          |
| 409    | Email already registered    |

---

#### POST /api/auth/login

Authenticates a user and returns a JWT token.

**Request body:**

```json
{
  "email": "john@example.com",
  "password": "SecurePassword123"
}
```

**Success response (200 OK):**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

**Error responses:**

| Status | Condition            |
| ------ | -------------------- |
| 400    | Validation failure   |
| 401    | Invalid credentials  |

---

#### GET /api/auth/me

Returns the authenticated user's profile. Requires a valid JWT token in the `Authorization` header.

**Headers:**

```
Authorization: Bearer <token>
```

**Success response (200 OK):**

```json
{
  "id": "d4e5f6a7-...",
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "createdAt": "2026-02-24T10:30:00Z"
}
```

**Error responses:**

| Status | Condition              |
| ------ | ---------------------- |
| 401    | Missing or invalid JWT |
| 404    | User not found         |

---

## Frontend Pages

### Register Page (`/register`)

A form that collects the user's first name, last name, email, and password. On successful registration the user is redirected to the login page.

### Login Page (`/login`)

A form that collects email and password. On successful authentication the JWT token is stored in `localStorage` and the user is redirected to the profile page.

### Profile Page (`/profile`)

Displays the authenticated user's first name, last name, and email. This page is protected by a route guard and is only accessible when a valid token exists. A **Sign Out** button clears the token and returns the user to the login page.

---

## Authentication Flow

1. The user registers via `POST /api/auth/register`. The password is hashed with BCrypt and stored in PostgreSQL.
2. The user logs in via `POST /api/auth/login`. The API verifies the password hash and returns a signed JWT token.
3. The React app stores the JWT in `localStorage` and includes it as a `Bearer` token in the `Authorization` header on subsequent requests.
4. Protected API endpoints (e.g. `GET /api/auth/me`) validate the JWT before processing the request. If the token is missing or invalid, a `401 Unauthorized` response is returned.
5. The frontend `<ProtectedRoute>` component checks the AuthContext and redirects unauthenticated users to the login page.

---

## Testing

### Unit Tests (11 tests)

Located in `backend/tests/UserAuth.UnitTests/`. These test the `AuthService` and `TokenService` in isolation using mocked dependencies.

```bash
cd backend
dotnet test tests/UserAuth.UnitTests --verbosity normal
```

Tests cover:
- Registration with new and duplicate emails
- Email normalisation (trimming and lowercasing)
- Login with valid credentials, wrong password, and non-existent email
- User details retrieval for existing and unknown users
- JWT token generation

### Integration Tests (7 tests)

Located in `backend/tests/UserAuth.IntegrationTests/`. These spin up the full ASP.NET Core pipeline using `WebApplicationFactory` with an in-memory SQLite database.

```bash
cd backend
dotnet test tests/UserAuth.IntegrationTests --verbosity normal
```

Tests cover:
- End-to-end registration (201), duplicate (409), and validation (400)
- End-to-end login with valid and invalid credentials
- Accessing the profile endpoint without a token (401)
- Accessing the profile endpoint with a valid token (200)

### Run All Tests

```bash
cd backend
dotnet test --verbosity normal
```

---

## Build Script

Cross-platform build scripts are provided to automate testing and Docker image creation.

**Windows (PowerShell):**

```powershell
.\build.ps1                   # Run tests then build Docker images
.\build.ps1 -Command test     # Run tests only
.\build.ps1 -Command docker   # Build Docker images only
```

**Linux / macOS:**

```bash
chmod +x build.sh
./build.sh          # Run tests then build Docker images
./build.sh test     # Run tests only
./build.sh docker   # Build Docker images only
```

---

## Configuration

### Environment Variables (Backend)

| Variable | Description | Default |
| -------- | ----------- | ------- |
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string | See `appsettings.json` |
| `Jwt__Secret` | HMAC-SHA256 signing key (min 32 chars) | Set in `appsettings.json` |
| `Jwt__Issuer` | Token issuer claim | `UserAuthApi` |
| `Jwt__Audience` | Token audience claim | `UserAuthClient` |
| `Jwt__ExpiryMinutes` | Token lifetime in minutes | `60` |
| `Cors__AllowedOrigins__0` | Allowed CORS origin | `http://localhost:3000` |

### Environment Variables (Frontend)

| Variable | Description | Default |
| -------- | ----------- | ------- |
| `REACT_APP_API_URL` | Base URL for API calls (set at build time) | `/api` |

---

## Design Decisions

### Clean Architecture

The backend is split into four projects (Domain, Application, Infrastructure, API) to enforce separation of concerns and keep business logic independent of framework-specific code. This makes it straightforward to swap data stores or web frameworks without touching the core logic.

### JWT Authentication

Stateless JWT tokens were chosen over session-based authentication because they are well-suited for API-first architectures and scale horizontally without requiring shared session storage.

### BCrypt Password Hashing

BCrypt is a widely trusted adaptive hashing algorithm. It is intentionally slow, making brute-force attacks impractical, and each hash includes a unique salt.

### Nginx Reverse Proxy

The frontend Docker container uses Nginx both to serve the React build output and to reverse-proxy `/api` requests to the backend. This means the browser only talks to a single origin, avoiding CORS issues in production.

### Docker Compose

All three services (PostgreSQL, API, frontend) are defined in a single `docker-compose.yml` file. The API container waits for PostgreSQL to be healthy before starting, and EF Core migrations are applied automatically on startup.

### SQLite for Integration Tests

Integration tests use an in-memory SQLite database instead of PostgreSQL. This keeps tests fast and removes the need for a running database instance during CI, while still exercising the full HTTP pipeline through `WebApplicationFactory`.