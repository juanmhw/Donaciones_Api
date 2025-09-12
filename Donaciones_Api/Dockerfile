# ===== Etapa 1: Build =====
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar solo el archivo .csproj primero (mejora el cache de capas)
COPY Donaciones_Api.csproj ./
RUN dotnet restore

# Ahora copiar el resto del código
COPY . .

# Publicar en modo Release a una carpeta limpia
RUN dotnet publish Donaciones_Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ===== Etapa 2: Runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Escucha en el puerto 8080 dentro del contenedor
ENV ASPNETCORE_URLS=http://+:8080

# Copiar los artefactos publicados desde la etapa anterior
COPY --from=build /app/publish .

# Exponer el puerto HTTP
EXPOSE 8080

# Arrancar la API (asegúrate que el DLL coincida con el nombre del proyecto)
ENTRYPOINT ["dotnet", "Donaciones_Api.dll"]
