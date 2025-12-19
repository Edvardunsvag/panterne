# Quiz API Backend (.NET 8)

A .NET 8 Web API backend for the quiz application with daily question generation, uniqueness checking, and Hangfire scheduling.

## Features

- **Daily Question Generation**: Automated daily generation of quiz questions using Hangfire
- **Uniqueness Checking**: Prevents duplicate questions using hash comparison and text similarity
- **Azure OpenAI Integration**: Uses Azure OpenAI for question generation and embeddings
- **PostgreSQL Database**: Entity Framework Core with PostgreSQL
- **RESTful API**: Clean API endpoints for frontend integration
- **Hangfire Dashboard**: Monitor background jobs

## Prerequisites

- .NET 8 SDK
- PostgreSQL (or use Docker Compose for local development)
- Azure OpenAI account and API key

## Setup Instructions

### 1. Clone and Navigate
```bash
cd backend/QuizApi
```

### 2. Install Dependencies
```bash
dotnet restore
```

### 3. Configure Settings

For local development, use environment variables or update `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5434;Database=QuizDb;Username=postgres;Password=your-password;"
  },
  "AzureOpenAI": {
    "Endpoint": "https://your-resource.openai.azure.com/",
    "ApiKey": "your-api-key",
    "DeploymentName": "gpt-4o-mini"
  }
}
```

**Note:** For Docker Compose setup, see the root [README](../README.md) and [Local Setup Guide](../docs/LOCAL_SETUP.md).

### 4. Create Database
```bash
dotnet ef database update
```

### 5. Run the Application
```bash
dotnet run
```

The API will be available at:
- **API**: `https://localhost:7000` or `http://localhost:5001`
- **Swagger**: `https://localhost:7000/swagger`
- **Hangfire Dashboard**: `https://localhost:7000/hangfire`

## API Endpoints

### Generate Quiz Questions
```http
POST /api/quiz/generate
Content-Type: application/json

{
  "category": "General Knowledge"
}
```

### Get Questions by Category
```http
GET /api/quiz/{category}?limit=10
```

### Get Daily Generation Status
```http
GET /api/quiz/{category}/daily-status
```

## Available Categories

- General Knowledge
- Science
- History
- Geography
- Entertainment
- Sports
- Name of the Capitals of Europe
- American presidents

## Daily Generation

Questions are automatically generated daily at 6:00 AM using Hangfire. Each category has a limit of 10 questions per day to prevent over-generation.

## Docker Support

### Using Docker Compose (Recommended)

Use the unified docker-compose file from the project root:

```bash
# From project root
docker compose -f docker-compose.local.yml up
```

This will start:
- Quiz API on port 5001
- PostgreSQL on port 5434
- Frontend on port 3000

### Environment Variables for Docker

- `ConnectionStrings__DefaultConnection`: PostgreSQL connection string (format: `Host=postgres;Port=5432;Database=QuizDb;Username=postgres;Password=<password>;`)
- `AzureOpenAI__Endpoint`: Azure OpenAI endpoint
- `AzureOpenAI__ApiKey`: Azure OpenAI API key
- `AzureOpenAI__DeploymentName`: Model deployment name

See [Environment Variables](../docs/ENVIRONMENT_VARIABLES.md) for complete reference.

## Database Schema

### Questions Table
- `Id`: Unique identifier
- `QuestionText`: The question text
- `Options`: Answer options (pipe-separated)
- `CorrectAnswer`: The correct answer
- `Source`: News source
- `Category`: Question category
- `GeneratedAt`: When the question was generated
- `Embedding`: Text embedding for similarity (comma-separated floats)
- `QuestionHash`: Hash for duplicate detection
- `CreatedAt`: Record creation timestamp

### DailyGenerationLogs Table
- `Id`: Unique identifier
- `Category`: Question category
- `QuestionsGenerated`: Number of questions generated
- `GenerationDate`: Date of generation
- `CreatedAt`: Record creation timestamp

## Development

### Add Migration
```bash
dotnet ef migrations add MigrationName
```

### Update Database
```bash
dotnet ef database update
```

### Run Tests
```bash
dotnet test
```

## Production Deployment

1. Deploy infrastructure using Bicep (creates Azure PostgreSQL automatically)
2. Set Azure OpenAI credentials via Bicep parameters
3. Configure CORS for your frontend domain
4. Deploy to Azure Container Apps

See [Production Deployment Guide](../docs/PRODUCTION_DEPLOYMENT.md) for detailed instructions.

## Troubleshooting

### PostgreSQL Connection Issues
- Ensure PostgreSQL is running (check Docker container if using Docker Compose)
- Verify connection string format: `Host=hostname;Port=5432;Database=dbname;Username=user;Password=pass;`
- Check database exists and user has proper permissions
- For production, ensure firewall rules allow Container Apps access

### Azure OpenAI Issues
- Verify endpoint and API key
- Check deployment name matches your Azure resource
- Ensure sufficient quota for API calls

### Hangfire Issues
- Check PostgreSQL connection for Hangfire storage
- Verify background service is running
- Monitor Hangfire dashboard for job status
- Ensure database migrations have been applied (Hangfire creates its own tables)

### Docker Issues
- Ensure all services are healthy: `docker compose -f docker-compose.local.yml ps`
- Check logs: `docker compose -f docker-compose.local.yml logs backend`
- Verify environment variables are set correctly in `.env.local` 