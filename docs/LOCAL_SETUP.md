# Local Development Setup Guide

This guide will walk you through setting up the entire application stack locally for development.

## Prerequisites

Before you begin, ensure you have the following installed:

- **Docker Desktop** (recommended) or Docker Engine + Docker Compose
- **Node.js 18+** (optional, for running frontend without Docker)
- **.NET 8 SDK** (optional, for running backend without Docker)
- **Azure OpenAI credentials** (for question generation)

## Step 1: Clone the Repository

```bash
git clone <repository-url>
cd panterne
```

## Step 2: Configure Environment Variables

1. Copy the environment template:
   ```bash
   cp .env.example .env.local
   ```

2. Edit `.env.local` and fill in your values:

   **Required Variables:**
   - `POSTGRES_PASSWORD`: Generate a secure password for PostgreSQL
   - `AZURE_OPENAI_ENDPOINT`: Your Azure OpenAI endpoint URL
   - `AZURE_OPENAI_API_KEY`: Your Azure OpenAI API key
   - `NEXT_PUBLIC_SUPABASE_URL`: Your Supabase project URL
   - `NEXT_PUBLIC_SUPABASE_ANON_KEY`: Your Supabase anonymous key

   **Optional Variables (have defaults):**
   - `POSTGRES_DB`: Database name (default: QuizDb)
   - `POSTGRES_USER`: Database user (default: postgres)
   - `POSTGRES_PORT`: External PostgreSQL port (default: 5434)
   - `BACKEND_PORT`: Backend API port (default: 5001)
   - `FRONTEND_PORT`: Frontend port (default: 3000)
   - `AZURE_OPENAI_DEPLOYMENT_NAME`: Model deployment (default: gpt-4o-mini)

3. Generate a secure password (optional):
   ```bash
   ./scripts/generate-env.sh
   ```

## Step 3: Start the Application Stack

### Option A: Using Docker Compose (Recommended)

Start all services:
```bash
docker compose -f docker-compose.local.yml up
```

Start in detached mode (background):
```bash
docker compose -f docker-compose.local.yml up -d
```

View logs:
```bash
docker compose -f docker-compose.local.yml logs -f
```

Stop all services:
```bash
docker compose -f docker-compose.local.yml down
```

Stop and remove volumes (clean slate):
```bash
docker compose -f docker-compose.local.yml down -v
```

### Option B: Using the Setup Script

```bash
./scripts/setup-local.sh
```

## Step 4: Verify Services Are Running

1. **Frontend**: Open http://localhost:3000 in your browser
2. **Backend API**: Open http://localhost:5001/swagger for API documentation
3. **Database**: Connect using your PostgreSQL client to `localhost:5434`

## Step 5: Run Database Migrations

The backend will automatically run migrations on startup. If you need to run them manually:

```bash
# Using Docker
docker compose -f docker-compose.local.yml exec backend dotnet ef database update --project /app

# Or locally (if .NET SDK is installed)
cd backend/QuizApi
dotnet ef database update
```

## Development Workflow

### Making Changes

1. **Frontend Changes**: 
   - Edit files in `frontend/`
   - Changes are hot-reloaded automatically
   - If using Docker, restart the frontend service:
     ```bash
     docker compose -f docker-compose.local.yml restart frontend
     ```

2. **Backend Changes**:
   - Edit files in `backend/QuizApi/`
   - Restart the backend service:
     ```bash
     docker compose -f docker-compose.local.yml restart backend
     ```

3. **Database Changes**:
   - Create a migration:
     ```bash
     cd backend/QuizApi
     dotnet ef migrations add MigrationName
     ```
   - Apply the migration:
     ```bash
     dotnet ef database update
     ```

### Running Services Without Docker

**Frontend:**
```bash
cd frontend
npm install
npm run dev
```

**Backend:**
```bash
cd backend/QuizApi
dotnet restore
dotnet run
```

**Database:**
Still use Docker for PostgreSQL, or install PostgreSQL locally and update connection string.

## Troubleshooting

### Port Already in Use

If you get port conflicts:

1. Check what's using the port:
   ```bash
   # macOS/Linux
   lsof -i :3000
   lsof -i :5001
   lsof -i :5434
   ```

2. Change ports in `.env.local`:
   ```bash
   FRONTEND_PORT=3001
   BACKEND_PORT=5002
   POSTGRES_PORT=5435
   ```

### Database Connection Issues

1. Ensure PostgreSQL container is healthy:
   ```bash
   docker compose -f docker-compose.local.yml ps
   ```

2. Check PostgreSQL logs:
   ```bash
   docker compose -f docker-compose.local.yml logs postgres
   ```

3. Verify connection string in `.env.local` matches container name and port

### Backend Not Starting

1. Check backend logs:
   ```bash
   docker compose -f docker-compose.local.yml logs backend
   ```

2. Verify Azure OpenAI credentials are correct
3. Ensure database is accessible

### Frontend Not Connecting to Backend

1. Verify `NEXT_PUBLIC_API_BASE_URL` in `.env.local` matches backend port
2. Check CORS settings in backend
3. Verify backend is running and accessible

### Clean Slate

To start completely fresh:

```bash
# Stop and remove all containers and volumes
docker compose -f docker-compose.local.yml down -v

# Remove any local build artifacts
cd frontend && rm -rf .next node_modules
cd ../backend && dotnet clean

# Restart
docker compose -f docker-compose.local.yml up --build
```

## Service URLs

| Service | URL | Description |
|---------|-----|-------------|
| Frontend | http://localhost:3000 | Main application UI |
| Backend API | http://localhost:5001 | REST API |
| Swagger | http://localhost:5001/swagger | API documentation |
| Hangfire | http://localhost:5001/hangfire | Background jobs dashboard |
| PostgreSQL | localhost:5434 | Database (user: postgres) |

## Next Steps

- Read [Environment Variables](ENVIRONMENT_VARIABLES.md) for detailed variable documentation
- Check [Production Deployment](PRODUCTION_DEPLOYMENT.md) for deployment instructions
- Review the [Backend README](../backend/README.md) for API details
