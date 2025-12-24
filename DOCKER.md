# Docker Setup Guide

This project is fully dockerized with Docker Compose for easy deployment and development.

## Prerequisites

- Docker Desktop installed and running
- Docker Compose (typically included with Docker Desktop)

## Quick Start

### 1. Build and Run with Docker Compose

```bash
docker-compose up -d
```

This command will:

- Build the .NET application Docker image
- Start a SQL Server 2022 container
- Start the .NET application container
- Create a network for inter-container communication

### 2. Access the Application

- **Application**: http://localhost
- **HTTPS**: https://localhost:443 (if HTTPS is configured)

### 3. Database Access

You can connect to SQL Server using:

- **Host**: localhost:1433
- **User**: sa
- **Password**: YourSecurePassword123!
- **Database**: CrudTestDb

### Common Commands

#### View running containers

```bash
docker-compose ps
```

#### View logs

```bash
docker-compose logs -f app
docker-compose logs -f mssql
```

#### Stop containers

```bash
docker-compose down
```

#### Remove all data (volumes)

```bash
docker-compose down -v
```

#### Rebuild the application image

```bash
docker-compose build --no-cache app
```

#### Rebuild and restart

```bash
docker-compose up -d --build
```

## Environment Configuration

### Development vs Production

The docker-compose.yml uses production settings. For development, create a `docker-compose.override.yml`:

```yaml
version: "3.8"

services:
  app:
    environment:
      ASPNETCORE_ENVIRONMENT: Development
      ASPNETCORE_URLS: http://+:80;https://+:443
    ports:
      - "5000:80"
      - "5001:443"
```

### Security Notes

**Important**: The password `YourSecurePassword123!` is for development only. For production:

1. Change the password in `docker-compose.yml`
2. Use environment variables or secrets management
3. Consider using `.env` file (add to .gitignore)

Create a `.env` file:

```
MSSQL_SA_PASSWORD=YourSecureProductionPassword123!
```

Update docker-compose.yml to use it:

```yaml
environment:
  SA_PASSWORD: "${MSSQL_SA_PASSWORD}"
```

## Database Initialization

The database is automatically created on first run. To reset:

```bash
docker-compose down -v
docker-compose up -d
```

## Troubleshooting

### Port already in use

Change ports in docker-compose.yml:

```yaml
ports:
  - "8080:80" # Instead of 80:80
  - "1433:1433" # Change first number for MSSQL
```

### SQL Server not starting

Check logs:

```bash
docker-compose logs mssql
```

Ensure at least 2GB RAM is available to Docker.

### Application can't connect to database

- Verify SQL Server is healthy: `docker-compose ps`
- Check connection string matches the service name and port
- Ensure network is created: `docker network ls`

### Rebuild everything from scratch

```bash
docker-compose down -v
docker system prune -a
docker-compose up -d --build
```

## Production Deployment

For production:

1. Use proper secrets management (Docker Secrets, Kubernetes)
2. Set ASPNETCORE_ENVIRONMENT to Production
3. Configure proper HTTPS certificates
4. Use strong, unique passwords
5. Configure resource limits and restart policies
6. Use health checks for monitoring
7. Set up proper logging and monitoring

## Docker Compose File Structure

- **mssql**: SQL Server 2022 container with persistent volume
- **app**: .NET application container
- **networks**: Shared bridge network for inter-container communication
- **volumes**: Persistent storage for SQL Server data

## Additional Notes

- The Dockerfile uses multi-stage builds for optimized image size
- Health checks ensure proper startup order
- The app waits for SQL Server to be ready before starting
- Environment variables can be overridden in `docker-compose.override.yml`
