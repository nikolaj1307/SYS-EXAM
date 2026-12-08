#!/bin/bash

# Load environment variables from .env
set -a
source ../../.env
set +a

# Build connection string using environment variables
CONN_STR="Server=localhost;Port=5432;Database=${ATTENDANCE_DB};User Id=${ATTENDANCE_USER};Password=${ATTENDANCE_PASSWORD};"

# Scaffold DbContext
dotnet ef dbcontext scaffold "$CONN_STR" \
  Npgsql.EntityFrameworkCore.PostgreSQL \
  --project ../ \
  --output-dir Models \
  --context-dir ./Repository \
  --context AttendanceVenueContext \
  --no-onconfiguring \
  --namespace Models \
  --context-namespace Repository \
  --force
