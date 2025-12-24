# Stage 1: Build stage
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["Mc2.CrudTest.sln", "./"]
COPY ["Mc2.CrudTest.Domain/Mc2.CrudTest.Domain.csproj", "Mc2.CrudTest.Domain/"]
COPY ["Mc2.CrudTest.Application/Mc2.CrudTest.Application.csproj", "Mc2.CrudTest.Application/"]
COPY ["Mc2.CrudTest.Infrastructure/Mc2.CrudTest.Infrastructure.csproj", "Mc2.CrudTest.Infrastructure/"]
COPY ["Mc2.CrudTest.Presentation/Client/Mc2.CrudTest.Presentation.Client.csproj", "Mc2.CrudTest.Presentation/Client/"]
COPY ["Mc2.CrudTest.Presentation/Shared/Mc2.CrudTest.Presentation.Shared.csproj", "Mc2.CrudTest.Presentation/Shared/"]
COPY ["Mc2.CrudTest.Presentation/Server/Mc2.CrudTest.Presentation.Server.csproj", "Mc2.CrudTest.Presentation/Server/"]
COPY ["Mc2.CrudTest.AcceptanceTests/Mc2.CrudTest.AcceptanceTests.csproj", "Mc2.CrudTest.AcceptanceTests/"]

# Copy source code
COPY ["Mc2.CrudTest.Domain/", "Mc2.CrudTest.Domain/"]
COPY ["Mc2.CrudTest.Application/", "Mc2.CrudTest.Application/"]
COPY ["Mc2.CrudTest.Infrastructure/", "Mc2.CrudTest.Infrastructure/"]
COPY ["Mc2.CrudTest.Presentation/", "Mc2.CrudTest.Presentation/"]
COPY ["Mc2.CrudTest.AcceptanceTests/", "Mc2.CrudTest.AcceptanceTests/"]

# Restore and build
RUN dotnet restore "Mc2.CrudTest.sln"
RUN dotnet build "Mc2.CrudTest.sln" -c Release -o /app/build

# Stage 2: Publish stage
FROM build AS publish
RUN dotnet publish "Mc2.CrudTest.Presentation/Server/Mc2.CrudTest.Presentation.Server.csproj" -c Release -o /app/publish

# Stage 3: Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 80 443

# Set environment variables
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "Mc2.CrudTest.Presentation.Server.dll"]
