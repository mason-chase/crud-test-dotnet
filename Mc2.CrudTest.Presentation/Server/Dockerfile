FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
WORKDIR /src/Mc2.CrudTest.Presentation/Server
RUN dotnet restore Mc2.CrudTest.Presentation.Server.csproj
RUN dotnet publish Mc2.CrudTest.Presentation.Server.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Mc2.CrudTest.Presentation.Server.dll"] 