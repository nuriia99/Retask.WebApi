FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["7. Retask.Web/Retask.Web.csproj", "7. Retask.Web/"]
RUN dotnet restore "./7. Retask.Web/Retask.Web.csproj"
COPY . .
RUN dotnet publish "./7. Retask.Web/Retask.Web.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
USER $APP_UID
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Retask.Web.dll"]
