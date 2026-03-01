# build.ps1 - runs tests and/or builds docker images
# usage: .\build.ps1 [-Command test|docker|all]

param(
    [ValidateSet("test", "docker", "all")]
    [string]$Command = "all"
)

$ErrorActionPreference = "Stop"

function Write-Step($msg) {
    Write-Host "[BUILD] $msg" -ForegroundColor Green
}

function Invoke-Tests {
    Write-Step "Restoring backend dependencies..."
    dotnet restore backend/UserAuth.sln

    Write-Step "Building backend solution..."
    dotnet build backend/UserAuth.sln -c Release --no-restore

    Write-Step "Running unit tests..."
    dotnet test backend/tests/UserAuth.UnitTests `
        -c Release --no-build --verbosity normal
    if ($LASTEXITCODE -ne 0) { throw "Unit tests failed." }

    Write-Step "Running integration tests..."
    dotnet test backend/tests/UserAuth.IntegrationTests `
        -c Release --no-build --verbosity normal
    if ($LASTEXITCODE -ne 0) { throw "Integration tests failed." }

    Write-Step "All tests passed."
}

function Invoke-DockerBuild {
    Write-Step "Building Docker images via Docker Compose..."
    docker compose build
    if ($LASTEXITCODE -ne 0) { throw "Docker build failed." }

    Write-Step "Docker images built successfully."
    Write-Host ""
    Write-Step "To start the application run:"
    Write-Host "  docker compose up"
    Write-Host ""
    Write-Host "  Frontend      : http://localhost:3000"
    Write-Host "  Auth Swagger  : http://localhost:5001/swagger"
    Write-Host "  User Swagger  : http://localhost:5002/swagger"
}

switch ($Command) {
    "test"   { Invoke-Tests }
    "docker" { Invoke-DockerBuild }
    "all"    { Invoke-Tests; Invoke-DockerBuild }
}

Write-Step "Done."
