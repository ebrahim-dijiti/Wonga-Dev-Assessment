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

This application demonstrates a complete login and registration workflow using a **microservice architecture**. It's made up of:

- An **Auth Service** (C# / ASP.NET Core) for user registration and login -- issues JWT tokens.
- A **User Service** (C# / ASP.NET Core) for profile retrieval -- validates JWTs issued by the Auth Service.
- A **React** single-page application with registration, login, and profile pages.
- **Nginx** acting as an API gateway, routing requests to the right service.
- A **PostgreSQL** database for persistent storage.
- **Docker Compose** to spin everything up with one command.

---

## Architecture

The backend is split into two independently deployable services behind an **API gateway**. Both share a common set of libraries following **Clean Architecture** principles.

```
                    Browser
                      |
                      v
              Nginx (API Gateway)
              port 3000
              |
    +---------+---------+
    |                   |
    v                   v
 Auth Service      User Service
 port 5001          port 5002
  - register         - get profile
  - login
    |                   |
    +---------+---------+
              |
              v
         PostgreSQL
         port 5432
```

### Shared Libraries (Clean Architecture)

Both microservices reference the same inner-layer libraries:

- **UserAuth.Domain** -- entity definitions (User)
- **UserAuth.Application** -- business logic, DTOs, service interfaces
- **UserAuth.Infrastructure** -- EF Core DbContext, repository implementations

Each layer only depends on the ones below it (Dependency Inversion). The microservices register only the dependencies they actually need.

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
| Reverse Proxy / API Gateway | Nginx                          |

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

This builds the images and starts four containers:

| Service       | URL                            | Description                       |
| ------------- | ------------------------------ | --------------------------------- |
| Frontend      | http://localhost:3000           | React app + API gateway (Nginx)   |
| Auth Service  | http://localhost:5001/swagger   | Registration and login            |
| User Service  | http://localhost:5002/swagger   | Profile retrieval                 |
| PostgreSQL    | localhost:5432                  | Database (`postgres` / `postgres`) |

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
|   |   |-- AuthService.Api/           # Auth microservice (register, login)
|   |   |-- UserService.Api/           # User microservice (profile)
|   |   |-- UserAuth.Api/              # Monolith fallback (used by integration tests)
|   |   |-- UserAuth.Application/      # Shared business logic, DTOs, interfaces
|   |   |-- UserAuth.Domain/           # Shared domain entities (User)
|   |   |-- UserAuth.Infrastructure/   # Shared EF Core DbContext, repos, migrations
|   |-- tests/
|   |   |-- UserAuth.UnitTests/        # Unit tests (AuthService, TokenService)
|   |   |-- UserAuth.IntegrationTests/ # Integration tests (full HTTP pipeline)
|   |-- Dockerfile                     # Monolith Dockerfile (test compat)
|   |-- Dockerfile.auth                # Auth microservice Dockerfile
|   |-- Dockerfile.user                # User microservice Dockerfile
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
|   |-- nginx.conf                     # Nginx API gateway config
|   |-- package.json
|
|-- docker-compose.yml                 # Orchestrates all microservices
|-- build.ps1                          # Build script (Windows PowerShell)
|-- build.sh                           # Build script (Linux / macOS)
|-- .gitignore
|-- README.md
```

---

## API Documentation

### Base URL

When running via Docker Compose, all API requests go through the Nginx gateway at `http://localhost:3000`.

The microservices are also accessible directly:
- Auth Service: `http://localhost:5001`
- User Service: `http://localhost:5002`

### Endpoints

#### Auth Service

##### POST /api/auth/register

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

##### POST /api/auth/login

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

#### User Service

##### GET /api/users/me

Returns the authenticated user's profile. Requires a valid JWT token (issued by the Auth Service) in the `Authorization` header.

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

A form that collects the user's first name, last name, email, and password. After registering successfully you get redirected to the login page.

### Login Page (`/login`)

Collects email and password. Once authenticated the JWT is stored in `localStorage` and you're taken to the profile page.

### Profile Page (`/profile`)

Shows the authenticated user's name and email. It's protected by a route guard so you can only see it with a valid token. There's a **Sign Out** button that clears the token and sends you back to login.

---

## Authentication Flow

1. User registers via `POST /api/auth/register` (routed to **Auth Service**). Password gets hashed with BCrypt before being stored.
2. User logs in via `POST /api/auth/login` (routed to **Auth Service**). The service checks the hash and returns a signed JWT.
3. The React app saves the JWT in `localStorage` and sends it as a `Bearer` token in the `Authorization` header.
4. Profile is fetched via `GET /api/users/me` (routed to **User Service**). This service validates the JWT using the same shared secret and returns the user's data. If the token is bad or missing you get a `401`.
5. On the frontend, `<ProtectedRoute>` checks the auth context and kicks unauthenticated users to login.

The JWT secret is shared between services through environment variables in `docker-compose.yml`, so tokens from the Auth Service are accepted by the User Service.

---

## Testing

### Unit Tests (11 tests)

Located in `backend/tests/UserAuth.UnitTests/`. Tests the `AuthService` and `TokenService` in isolation with mocked dependencies.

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

Located in `backend/tests/UserAuth.IntegrationTests/`. Spins up the full ASP.NET Core pipeline with `WebApplicationFactory` and an in-memory SQLite database.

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

The backend is split into four projects (Domain, Application, Infrastructure, API) to keep concerns separated. Business logic doesn't depend on framework-specific code, which makes it easy to swap out the data store or web framework without touching core logic.

### JWT Authentication

Went with stateless JWT tokens instead of sessions since they work well for API-first apps and scale horizontally without needing shared session storage.

### BCrypt Password Hashing

BCrypt is tried and tested for password hashing. It's intentionally slow which makes brute-force impractical, and each hash gets its own salt.

### Nginx API Gateway

The frontend's Nginx container doubles as an **API gateway**. It routes `/api/auth/*` to the Auth Service and `/api/users/*` to the User Service. Since the browser only talks to one origin (port 3000) there are no CORS headaches.

### Microservice Architecture

The backend is split into two services that can be deployed independently:

- **Auth Service** -- handles registration and login, issues JWT tokens
- **User Service** -- handles profile retrieval, validates JWT tokens

They share the same inner-layer libraries (Domain, Application, Infrastructure) through project references but run as separate containers. The shared JWT secret lets tokens work across services. In production you'd probably give each service its own database, but for this project they share one Postgres instance to keep it simple.

### Docker Compose

Four services (PostgreSQL, Auth Service, User Service, frontend) are defined in `docker-compose.yml`. The API containers wait for Postgres to be healthy before starting, and EF Core migrations run automatically on startup.

### SQLite for Integration Tests

Integration tests use in-memory SQLite instead of Postgres. This keeps tests fast and means you don't need a running database for CI, while still exercising the full HTTP pipeline via `WebApplicationFactory`.