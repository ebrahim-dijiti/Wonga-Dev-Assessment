<#
.SYNOPSIS
    Build script for the UserAuth application (Windows).

.DESCRIPTION
    Runs backend tests and builds Docker images.

.PARAMETER Command
    The action to perform: 'test', 'docker', or 'all' (default).

.EXAMPLE
    .\build.ps1            # Run tests then build Docker images
    .\build.ps1 -Command test    # Run tests only
    .\build.ps1 -Command docker  # Build Docker images only
#>

param(
    [ValidateSet("test", "docker", "all")]
    [string]$Command = "all"
)

$ErrorActionPreference = "Stop"

function Write-Step($msg) {
    Write-Host "[BUILD] $msg" -ForegroundColor Green
}

# ---- Run backend tests ----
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

# ---- Build Docker images ----
function Invoke-DockerBuild {
    Write-Step "Building Docker images via Docker Compose..."
    docker compose build
    if ($LASTEXITCODE -ne 0) { throw "Docker build failed." }

    Write-Step "Docker images built successfully."
    Write-Host ""
    Write-Step "To start the application run:"
    Write-Host "  docker compose up"
    Write-Host ""
    Write-Host "  Frontend  : http://localhost:3000"
    Write-Host "  API       : http://localhost:5000"
    Write-Host "  Swagger   : http://localhost:5000/swagger"
}

# ---- Main ----
switch ($Command) {
    "test"   { Invoke-Tests }
    "docker" { Invoke-DockerBuild }
    "all"    { Invoke-Tests; Invoke-DockerBuild }
}

Write-Step "Done."
