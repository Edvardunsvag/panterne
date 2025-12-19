# Environment Variables Reference

Complete reference for all environment variables used in the application.

## Local Development (.env.local)

### Database Configuration

| Variable | Description | Default | Required |
|----------|-------------|---------|----------|
| `POSTGRES_DB` | PostgreSQL database name | `QuizDb` | No |
| `POSTGRES_USER` | PostgreSQL username | `postgres` | No |
| `POSTGRES_PASSWORD` | PostgreSQL password | - | **Yes** |
| `POSTGRES_PORT` | External PostgreSQL port | `5434` | No |

### Backend Configuration

| Variable | Description | Default | Required |
|----------|-------------|---------|----------|
| `ASPNETCORE_ENVIRONMENT` | .NET environment | `Development` | No |
| `BACKEND_PORT` | Backend API port | `5001` | No |
| `AZURE_OPENAI_ENDPOINT` | Azure OpenAI endpoint URL | - | **Yes** |
| `AZURE_OPENAI_API_KEY` | Azure OpenAI API key | - | **Yes** |
| `AZURE_OPENAI_DEPLOYMENT_NAME` | Model deployment name | `gpt-4o-mini` | No |

### Frontend Configuration

| Variable | Description | Default | Required |
|----------|-------------|---------|----------|
| `FRONTEND_PORT` | Frontend port | `3000` | No |
| `NEXT_PUBLIC_API_BASE_URL` | Backend API URL | `http://localhost:5001` | No |
| `NEXT_PUBLIC_SUPABASE_URL` | Supabase project URL | - | **Yes** |
| `NEXT_PUBLIC_SUPABASE_ANON_KEY` | Supabase anonymous key | - | **Yes** |

## Production (Azure Container Apps)

### Backend Environment Variables

Set via Bicep template or Azure Portal:

| Variable | Description | Source |
|----------|-------------|--------|
| `ASPNETCORE_ENVIRONMENT` | .NET environment | Bicep (set to `Production`) |
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string | Bicep (generated from PostgreSQL server) |
| `AzureOpenAI__Endpoint` | Azure OpenAI endpoint | Bicep parameter |
| `AzureOpenAI__ApiKey` | Azure OpenAI API key | Bicep parameter |
| `AzureOpenAI__DeploymentName` | Model deployment name | Bicep parameter |

### Frontend Environment Variables

| Variable | Description | Source |
|----------|-------------|--------|
| `NODE_ENV` | Node environment | Bicep (set to `production`) |
| `NEXT_PUBLIC_API_BASE_URL` | Backend API URL | Bicep (auto-configured to backend FQDN) |

**Note:** Supabase variables are set as build arguments during Docker build, not runtime environment variables.

## Environment Variable Naming Conventions

### .NET Configuration

.NET uses double underscore (`__`) for nested configuration:

- `ConnectionStrings__DefaultConnection` → `ConnectionStrings:DefaultConnection` in appsettings.json
- `AzureOpenAI__Endpoint` → `AzureOpenAI:Endpoint` in appsettings.json
- `AzureOpenAI__ApiKey` → `AzureOpenAI:ApiKey` in appsettings.json

### Next.js Configuration

Next.js requires `NEXT_PUBLIC_` prefix for client-side accessible variables:

- `NEXT_PUBLIC_API_BASE_URL` - Accessible in browser
- `NEXT_PUBLIC_SUPABASE_URL` - Accessible in browser
- `NEXT_PUBLIC_SUPABASE_ANON_KEY` - Accessible in browser

Variables without `NEXT_PUBLIC_` prefix are only available server-side.

## Connection String Format

### PostgreSQL Connection String

**Local Development:**
```
Host=postgres;Port=5432;Database=QuizDb;Username=postgres;Password=<password>;
```

**Production (Azure PostgreSQL):**
```
Host=<server-fqdn>;Port=5432;Database=QuizDb;Username=<admin-user>;Password=<admin-password>;SSL Mode=Require;
```

### Connection String Components

- `Host`: Database server hostname
- `Port`: Database port (5432 for PostgreSQL)
- `Database`: Database name
- `Username`: Database username
- `Password`: Database password
- `SSL Mode`: `Require` for production, optional for local

## Setting Environment Variables

### Local Development

1. **Using .env.local file:**
   ```bash
   cp .env.example .env.local
   # Edit .env.local
   ```

2. **Using Docker Compose:**
   ```yaml
   environment:
     - POSTGRES_PASSWORD=${POSTGRES_PASSWORD}
   ```

3. **Using export (temporary):**
   ```bash
   export POSTGRES_PASSWORD=mysecretpassword
   ```

### Production

1. **Via Bicep Template:**
   ```bicep
   env: [
     {
       name: 'ASPNETCORE_ENVIRONMENT'
       value: 'Production'
     }
   ]
   ```

2. **Via Azure Portal:**
   - Navigate to Container App → Configuration → Environment variables
   - Add or edit variables

3. **Via Azure CLI:**
   ```bash
   az containerapp update \
     --name quiz-backend \
     --resource-group forte-quiz-edvard \
     --set-env-vars "ASPNETCORE_ENVIRONMENT=Production"
   ```

## Security Best Practices

1. **Never commit secrets:**
   - `.env.local` is gitignored
   - Use `.env.example` as template only
   - Never commit actual passwords or API keys

2. **Use secure passwords:**
   - Generate strong passwords (minimum 16 characters)
   - Use different passwords for each environment
   - Rotate passwords regularly

3. **Use Azure Key Vault (Production):**
   - Store sensitive values in Key Vault
   - Reference from Container Apps (future enhancement)

4. **Limit exposure:**
   - Only expose `NEXT_PUBLIC_` variables that are truly needed client-side
   - Keep API keys and connection strings server-side only

## Generating Secure Passwords

### Using OpenSSL
```bash
openssl rand -base64 32
```

### Using PowerShell (Windows)
```powershell
[Convert]::ToBase64String((1..32 | ForEach-Object { Get-Random -Minimum 0 -Maximum 256 }))
```

## Validation

### Check Required Variables

**Local:**
```bash
# Check if .env.local exists
test -f .env.local && echo ".env.local exists" || echo ".env.local missing"

# View variables (be careful with secrets)
cat .env.local | grep -v "PASSWORD\|KEY" 
```

**Production:**
```bash
# Check Container App environment variables
az containerapp show \
  --name quiz-backend \
  --resource-group forte-quiz-edvard \
  --query "properties.template.containers[0].env"
```

## Troubleshooting

### Variable Not Found

1. **Check variable name spelling** (case-sensitive)
2. **Verify .env.local exists** and is in project root
3. **Restart services** after changing environment variables
4. **Check Docker Compose** uses `${VARIABLE_NAME}` syntax

### Wrong Value

1. **Check for typos** in variable values
2. **Verify no extra spaces** or quotes
3. **Check variable precedence** (environment > .env.local > defaults)

### Client-Side Variable Not Available

1. **Ensure `NEXT_PUBLIC_` prefix** is used
2. **Rebuild frontend** after adding new variables
3. **Check browser console** for undefined values

## Example .env.local

```bash
# Database
POSTGRES_DB=QuizDb
POSTGRES_USER=postgres
POSTGRES_PASSWORD=SecurePassword123!@#
POSTGRES_PORT=5434

# Backend
ASPNETCORE_ENVIRONMENT=Development
BACKEND_PORT=5001
AZURE_OPENAI_ENDPOINT=https://your-resource.openai.azure.com/
AZURE_OPENAI_API_KEY=your-api-key-here
AZURE_OPENAI_DEPLOYMENT_NAME=gpt-4o-mini

# Frontend
FRONTEND_PORT=3000
NEXT_PUBLIC_API_BASE_URL=http://localhost:5001
NEXT_PUBLIC_SUPABASE_URL=https://your-project.supabase.co
NEXT_PUBLIC_SUPABASE_ANON_KEY=your-anon-key-here
```

## Related Documentation

- [Local Setup Guide](LOCAL_SETUP.md) - Setting up local development
- [Production Deployment](PRODUCTION_DEPLOYMENT.md) - Production configuration
- [Backend README](../backend/README.md) - Backend-specific configuration
