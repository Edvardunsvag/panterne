#!/bin/bash

# Generate .env.local with secure passwords
set -e

echo "🔐 Generating .env.local with secure passwords..."

# Check if .env.local already exists
if [ -f .env.local ]; then
    read -p ".env.local already exists. Overwrite? (y/N): " -n 1 -r
    echo
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        echo "Cancelled."
        exit 0
    fi
fi

# Check if .env.example exists
if [ ! -f .env.example ]; then
    echo "❌ .env.example not found. Please create it first."
    exit 1
fi

# Generate secure password
if command -v openssl &> /dev/null; then
    SECURE_PASSWORD=$(openssl rand -base64 32 | tr -d "=+/" | cut -c1-25)
elif command -v pwgen &> /dev/null; then
    SECURE_PASSWORD=$(pwgen -s 25 1)
else
    # Fallback: use /dev/urandom
    SECURE_PASSWORD=$(cat /dev/urandom | tr -dc 'a-zA-Z0-9!@#$%^&*' | fold -w 25 | head -n 1)
fi

# Copy template
cp .env.example .env.local

# Replace password placeholder
if [[ "$OSTYPE" == "darwin"* ]]; then
    # macOS
    sed -i '' "s/CHANGE_ME_TO_SECURE_PASSWORD/$SECURE_PASSWORD/g" .env.local
else
    # Linux
    sed -i "s/CHANGE_ME_TO_SECURE_PASSWORD/$SECURE_PASSWORD/g" .env.local
fi

echo "✅ Generated .env.local"
echo ""
echo "⚠️  IMPORTANT: You still need to fill in:"
echo "   - AZURE_OPENAI_ENDPOINT"
echo "   - AZURE_OPENAI_API_KEY"
echo "   - NEXT_PUBLIC_SUPABASE_URL"
echo "   - NEXT_PUBLIC_SUPABASE_ANON_KEY"
echo ""
echo "📝 Generated PostgreSQL password: $SECURE_PASSWORD"
echo "   (Saved in .env.local)"
echo ""
echo "🔒 Keep .env.local secure and never commit it to version control!"
