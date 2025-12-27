FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Mc2.CrudTest.sln .
COPY Mc2.CrudTest.Core.Domain/ Mc2.CrudTest.Core.Domain/
COPY Mc2.CrudTest.Infrastructure/ Mc2.CrudTest.Infrastructure/
COPY Mc2.CrudTest.Presentation/ Mc2.CrudTest.Presentation/
COPY Mc2.CrudTest.AcceptanceTests/ Mc2.CrudTest.AcceptanceTests/

RUN dotnet restore Mc2.CrudTest.sln

WORKDIR /src/Mc2.CrudTest.Presentation/Server
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Mc2.CrudTest.Presentation.Server.dll"]