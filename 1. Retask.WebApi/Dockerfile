# Consulte https://aka.ms/customizecontainer para aprender a personalizar su contenedor de depuración y cómo Visual Studio usa este Dockerfile para compilar sus imágenes para una depuración más rápida.

# Esta fase se usa cuando se ejecuta desde VS en modo rápido (valor predeterminado para la configuración de depuración)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Esta fase se usa para compilar el proyecto de servicio
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["1. Retask.WebApi/Retask.WebApi.csproj", "1. Retask.WebApi/"]
COPY ["2. Retask.Application/Retask.Application.csproj", "2. Retask.Application/"]
COPY ["3. Retask.Domain/Retask.Domain.csproj", "3. Retask.Domain/"]
COPY ["4. Retask.Infrastructure/Retask.Infrastructure.csproj", "4. Retask.Infrastructure/"]
COPY ["5. Retask.XCutting/Retask.XCutting.csproj", "5. Retask.XCutting/"]
RUN dotnet restore "./1. Retask.WebApi/Retask.WebApi.csproj"
COPY . .
WORKDIR "/src/1. Retask.WebApi"
RUN dotnet build "./Retask.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

# Esta fase se usa para publicar el proyecto de servicio que se copiará en la fase final.
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Retask.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

# Esta fase se usa en producción o cuando se ejecuta desde VS en modo normal (valor predeterminado cuando no se usa la configuración de depuración)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Retask.WebApi.dll"]
