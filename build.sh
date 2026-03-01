#!/usr/bin/env bash
# build.sh - runs tests and/or builds Docker images
#
# Usage:
#   chmod +x build.sh
#   ./build.sh          # Build everything
#   ./build.sh test     # Run tests only
#   ./build.sh docker   # Build Docker images only
#   ./build.sh all      # Run tests then build Docker images (default)

set -euo pipefail

RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m'

log()   { echo -e "${GREEN}[BUILD]${NC} $1"; }
warn()  { echo -e "${YELLOW}[WARN]${NC}  $1"; }
fail()  { echo -e "${RED}[FAIL]${NC}  $1"; exit 1; }

COMMAND="${1:-all}"

run_tests() {
    log "Restoring backend dependencies..."
    dotnet restore backend/UserAuth.sln

    log "Building backend solution..."
    dotnet build backend/UserAuth.sln -c Release --no-restore

    log "Running unit tests..."
    dotnet test backend/tests/UserAuth.UnitTests \
        -c Release --no-build --verbosity normal

    log "Running integration tests..."
    dotnet test backend/tests/UserAuth.IntegrationTests \
        -c Release --no-build --verbosity normal

    log "All tests passed."
}

build_docker() {
    log "Building Docker images via Docker Compose..."
    docker compose build

    log "Docker images built successfully."
    echo ""
    log "To start the application run:"
    echo "  docker compose up"
    echo ""
    echo "  Frontend      : http://localhost:3000"
    echo "  Auth Swagger  : http://localhost:5001/swagger"
    echo "  User Swagger  : http://localhost:5002/swagger"
}

case "$COMMAND" in
    test)
        run_tests
        ;;
    docker)
        build_docker
        ;;
    all)
        run_tests
        build_docker
        ;;
    *)
        fail "Unknown command: $COMMAND. Use 'test', 'docker', or 'all'."
        ;;
esac

log "Done."
