# Production Deployment Guide

This guide covers deploying the application to Azure using Infrastructure as Code (Bicep).

## Prerequisites

- Azure subscription with appropriate permissions
- Azure CLI installed and configured
- Docker installed (for building images)
- GitHub repository with GitHub Actions enabled (for CI/CD)

## Architecture Overview

The production infrastructure includes:

- **Azure Container Apps**: Hosts frontend and backend containers
- **Azure Container Registry**: Stores Docker images
- **Azure PostgreSQL Flexible Server**: Managed database
- **Azure Log Analytics**: Centralized logging
- **Managed Identity**: Secure access to resources

## Deployment Methods

### Method 1: GitHub Actions (Automated)

The repository includes a GitHub Actions workflow that automatically deploys on push to `main` branch.

**Required GitHub Secrets:**

- `AZURE_CLIENT_ID`: Service principal client ID
- `AZURE_TENANT_ID`: Azure tenant ID
- `AZURE_SUBSCRIPTION_ID`: Azure subscription ID
- `SQL_CONNECTION_STRING`: PostgreSQL connection string (if not using managed database)
- `AZURE_OPENAI_API_KEY`: Azure OpenAI API key
- `SUPABASE_URL`: Supabase project URL
- `SUPABASE_ANON_KEY`: Supabase anonymous key

**Deployment Process:**

1. Push to `main` branch
2. GitHub Actions will:
   - Build Docker images
   - Push to Azure Container Registry
   - Deploy infrastructure using Bicep
   - Update container apps with new images

### Method 2: Manual Deployment

#### Step 1: Build and Push Docker Images

```bash
# Build and push frontend
cd frontend
docker build -f Dockerfile.prod -t fortequizcontainerregistry.azurecr.io/quiz-frontend:latest .
docker push fortequizcontainerregistry.azurecr.io/quiz-frontend:latest

# Build and push backend
cd ../backend
docker build -t fortequizcontainerregistry.azurecr.io/quiz-backend:latest .
docker push fortequizcontainerregistry.azurecr.io/quiz-backend:latest
```

Or use the provided script:
```bash
./scripts/build-and-push.sh
```

#### Step 2: Deploy Infrastructure

1. **Login to Azure:**
   ```bash
   az login
   az account set --subscription <your-subscription-id>
   ```

2. **Create Resource Group (if needed):**
   ```bash
   az group create \
     --name forte-quiz-edvard \
     --location "West Europe"
   ```

3. **Create Managed Identity (if needed):**
   ```bash
   az identity create \
     --name forte-quiz-managed-identity \
     --resource-group forte-quiz-edvard
   ```

4. **Deploy Bicep Template:**
   ```bash
   az deployment group create \
     --resource-group forte-quiz-edvard \
     --template-file infrastructure/deployment.bicep \
     --parameters @infrastructure/parameters.json \
     --parameters postgresAdminPassword="<secure-password>" \
     --parameters azureOpenAIEndpoint="<your-endpoint>" \
     --parameters azureOpenAIApiKey="<your-key>"
   ```

#### Step 3: Update Container Apps

After infrastructure is deployed, update container apps with new images:

```bash
az containerapp update \
  --name quiz-frontend \
  --resource-group forte-quiz-edvard \
  --image fortequizcontainerregistry.azurecr.io/quiz-frontend:latest

az containerapp update \
  --name quiz-backend \
  --resource-group forte-quiz-edvard \
  --image fortequizcontainerregistry.azurecr.io/quiz-backend:latest
```

## Infrastructure Components

### Azure PostgreSQL Flexible Server

The Bicep template creates a PostgreSQL Flexible Server with:

- **SKU**: Standard_B1ms (Burstable, 1 vCore, 2GB RAM)
- **Storage**: 32GB
- **Backup**: 7 days retention
- **Version**: PostgreSQL 15
- **Firewall**: Allows Azure services and Container Apps

**Connection String Format:**
```
Host=<server-fqdn>;Port=5432;Database=QuizDb;Username=<admin-user>;Password=<admin-password>;SSL Mode=Require;
```

### Azure Container Apps

**Frontend Container App:**
- Port: 443
- Environment: Production
- Resources: 0.5 CPU, 1Gi memory
- Scaling: 1-3 replicas
- Environment Variables:
  - `NODE_ENV=production`
  - `NEXT_PUBLIC_API_BASE_URL`: Auto-configured to backend URL

**Backend Container App:**
- Port: 80
- Environment: Production
- Resources: 0.5 CPU, 1Gi memory
- Scaling: 1-3 replicas
- Environment Variables:
  - `ASPNETCORE_ENVIRONMENT=Production`
  - `ConnectionStrings__DefaultConnection`: PostgreSQL connection string
  - Azure OpenAI configuration

### Network Configuration

- Container Apps use external ingress with HTTPS
- PostgreSQL firewall allows Azure services (0.0.0.0-0.0.0.0)
- Container Apps can access PostgreSQL via managed identity (future enhancement)

## Configuration

### Update Parameters

Edit `infrastructure/parameters.json`:

```json
{
  "backendImage": {
    "value": "fortequizcontainerregistry.azurecr.io/quiz-backend:latest"
  },
  "azureOpenAIDeploymentName": {
    "value": "gpt-4o-mini"
  },
  "azureOpenAIEndpoint": {
    "value": "https://your-resource.openai.azure.com/"
  }
}
```

### Environment-Specific Deployments

For different environments (dev, staging, prod), create separate parameter files:

- `infrastructure/parameters.dev.json`
- `infrastructure/parameters.staging.json`
- `infrastructure/parameters.prod.json`

Deploy with:
```bash
az deployment group create \
  --resource-group forte-quiz-dev \
  --template-file infrastructure/deployment.bicep \
  --parameters @infrastructure/parameters.dev.json \
  ...
```

## Monitoring and Logs

### View Logs

**Container App Logs:**
```bash
az containerapp logs show \
  --name quiz-frontend \
  --resource-group forte-quiz-edvard \
  --follow
```

**Log Analytics:**
- Navigate to Azure Portal
- Go to Log Analytics Workspace: `law-quiz`
- Query logs using KQL

### Health Checks

Container Apps include health checks. Monitor via:
- Azure Portal → Container Apps → Health
- Application Insights (if configured)

## Scaling

### Manual Scaling

```bash
# Scale frontend
az containerapp update \
  --name quiz-frontend \
  --resource-group forte-quiz-edvard \
  --min-replicas 2 \
  --max-replicas 5
```

### Auto-Scaling

Configured in Bicep template:
- Min replicas: 1
- Max replicas: 3

Adjust in `infrastructure/deployment.bicep`:
```bicep
scale: {
  minReplicas: 1
  maxReplicas: 5  // Increase for higher traffic
}
```

## Database Management

### Run Migrations

Migrations run automatically on backend startup. To run manually:

```bash
# Connect to container
az containerapp exec \
  --name quiz-backend \
  --resource-group forte-quiz-edvard \
  --command "/bin/sh"

# Inside container
dotnet ef database update --project /app
```

### Backup and Restore

PostgreSQL backups are automatic (7-day retention). To restore:

1. Use Azure Portal → PostgreSQL → Backups
2. Or use `pg_restore` with connection string

## Security Best Practices

1. **Secrets Management:**
   - Use Azure Key Vault for sensitive values (future enhancement)
   - Never commit secrets to repository
   - Rotate passwords regularly

2. **Network Security:**
   - Restrict PostgreSQL firewall to specific IPs when possible
   - Use private endpoints for production (future enhancement)
   - Enable SSL for all database connections

3. **Identity:**
   - Use managed identity for service-to-service authentication
   - Follow principle of least privilege

4. **Container Security:**
   - Regularly update base images
   - Scan images for vulnerabilities
   - Use non-root users in containers

## Troubleshooting

### Container App Not Starting

1. Check logs:
   ```bash
   az containerapp logs show --name quiz-backend --resource-group forte-quiz-edvard
   ```

2. Verify environment variables are set correctly
3. Check image exists in Container Registry
4. Verify managed identity has proper permissions

### Database Connection Issues

1. Check PostgreSQL firewall rules
2. Verify connection string format
3. Test connection from Container App:
   ```bash
   az containerapp exec --name quiz-backend --resource-group forte-quiz-edvard --command "psql <connection-string>"
   ```

### Image Pull Errors

1. Verify Container Registry authentication
2. Check managed identity has AcrPull role
3. Ensure image exists and is tagged correctly

## Cost Optimization

- **Container Apps**: Pay per use, scale to zero when not needed
- **PostgreSQL**: Use Burstable SKU for development, scale up for production
- **Log Analytics**: Adjust retention period based on needs
- **Container Registry**: Use Basic tier for development

## Rollback Procedure

1. **Rollback Container App:**
   ```bash
   az containerapp revision list \
     --name quiz-frontend \
     --resource-group forte-quiz-edvard
   
   az containerapp ingress traffic set \
     --name quiz-frontend \
     --resource-group forte-quiz-edvard \
     --revision-weight <previous-revision>=100
   ```

2. **Rollback Infrastructure:**
   - Redeploy previous version of Bicep template
   - Or manually revert changes in Azure Portal

## Next Steps

- Set up Application Insights for advanced monitoring
- Configure custom domains and SSL certificates
- Implement blue-green deployments
- Set up automated backups for database
- Configure alerting and notifications
