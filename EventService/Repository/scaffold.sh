#!/bin/bash

# Load environment variables from .env
set -a
source ../../.env
set +a

# Build connection string using environment variables
CONN_STR="Server=localhost;Port=5433;Database=${EVENT_DB};User Id=${EVENT_USER};Password=${EVENT_PASSWORD};"

# Scaffold DbContext
dotnet ef dbcontext scaffold "$CONN_STR" \
  Npgsql.EntityFrameworkCore.PostgreSQL \
  --project ../ \
  --output-dir Models \
  --context-dir ./Repository \
  --context EventContext \
  --no-onconfiguring \
  --namespace Models \
  --context-namespace Repository \
  --force
