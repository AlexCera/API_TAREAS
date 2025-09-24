# Etapa 1: 'build' - Construir la aplicación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copia los archivos del proyecto para restaurar las dependencias
COPY API_TAREAS.sln .
COPY API_TAREAS.Core/*.csproj ./API_TAREAS.Core/
COPY API_TAREAS.Infrastructure/*.csproj ./API_TAREAS.Infrastructure/
COPY API_TAREAS.API/*.csproj ./API_TAREAS.API/
RUN dotnet restore

# Copia el resto del código fuente y publica la aplicación
COPY . .
WORKDIR /app/API_TAREAS.API
RUN dotnet publish -c Release -o out

# Etapa 2: 'final' - Usar una imagen más ligera para ejecutar la aplicación
# Usa una imagen base de ASP.NET Core 8, que es más pequeña y solo contiene lo necesario
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/API_TAREAS.API/out .

# Define el punto de entrada para ejecutar la aplicación
ENTRYPOINT ["dotnet", "API_TAREAS.API.dll"]