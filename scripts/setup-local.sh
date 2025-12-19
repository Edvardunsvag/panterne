#!/bin/bash

# One-command local setup script
set -e

echo "🚀 Setting up local development environment..."

# Check if Docker is running
if ! docker info > /dev/null 2>&1; then
    echo "❌ Docker is not running. Please start Docker Desktop and try again."
    exit 1
fi

# Check if .env.local exists
if [ ! -f .env.local ]; then
    echo "📝 .env.local not found. Creating from template..."
    if [ ! -f .env.example ]; then
        echo "❌ .env.example not found. Please create it first."
        exit 1
    fi
    cp .env.example .env.local
    echo "✅ Created .env.local from template"
    echo "⚠️  Please edit .env.local and fill in your configuration values before continuing."
    echo "   Required: POSTGRES_PASSWORD, AZURE_OPENAI_ENDPOINT, AZURE_OPENAI_API_KEY,"
    echo "             NEXT_PUBLIC_SUPABASE_URL, NEXT_PUBLIC_SUPABASE_ANON_KEY"
    read -p "Press Enter after you've updated .env.local..."
fi

# Validate required environment variables
echo "🔍 Validating environment variables..."
source .env.local 2>/dev/null || true

REQUIRED_VARS=("POSTGRES_PASSWORD" "AZURE_OPENAI_ENDPOINT" "AZURE_OPENAI_API_KEY" "NEXT_PUBLIC_SUPABASE_URL" "NEXT_PUBLIC_SUPABASE_ANON_KEY")
MISSING_VARS=()

for var in "${REQUIRED_VARS[@]}"; do
    if [ -z "${!var}" ] || [ "${!var}" == "CHANGE_ME_TO_SECURE_PASSWORD" ] || [[ "${!var}" == *"your-"* ]]; then
        MISSING_VARS+=("$var")
    fi
done

if [ ${#MISSING_VARS[@]} -ne 0 ]; then
    echo "❌ Missing or incomplete required environment variables:"
    for var in "${MISSING_VARS[@]}"; do
        echo "   - $var"
    done
    echo "Please update .env.local and try again."
    exit 1
fi

echo "✅ Environment variables validated"

# Build and start services
echo "🐳 Building and starting Docker containers..."
docker compose -f docker-compose.local.yml up --build -d

# Wait for services to be healthy
echo "⏳ Waiting for services to be ready..."
sleep 5

# Check service health
echo "🏥 Checking service health..."
MAX_ATTEMPTS=30
ATTEMPT=0

while [ $ATTEMPT -lt $MAX_ATTEMPTS ]; do
    if docker compose -f docker-compose.local.yml ps | grep -q "healthy\|running"; then
        break
    fi
    ATTEMPT=$((ATTEMPT + 1))
    echo "   Attempt $ATTEMPT/$MAX_ATTEMPTS..."
    sleep 2
done

# Display service status
echo ""
echo "📊 Service Status:"
docker compose -f docker-compose.local.yml ps

echo ""
echo "✅ Setup complete!"
echo ""
echo "🌐 Services are available at:"
echo "   - Frontend:    http://localhost:${FRONTEND_PORT:-3000}"
echo "   - Backend API: http://localhost:${BACKEND_PORT:-5001}"
echo "   - Swagger:     http://localhost:${BACKEND_PORT:-5001}/swagger"
echo "   - Hangfire:    http://localhost:${BACKEND_PORT:-5001}/hangfire"
echo ""
echo "📝 Useful commands:"
echo "   - View logs:    docker compose -f docker-compose.local.yml logs -f"
echo "   - Stop:         docker compose -f docker-compose.local.yml down"
echo "   - Restart:      docker compose -f docker-compose.local.yml restart"
echo ""
echo "📚 For more information, see docs/LOCAL_SETUP.md"
