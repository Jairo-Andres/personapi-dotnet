FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Primero solo los proyectos: así Docker reutiliza la capa de paquetes si solo cambia el código.
COPY Directory.Build.props ./
COPY personapi-dotnet/personapi-dotnet.csproj personapi-dotnet/
RUN dotnet restore personapi-dotnet/personapi-dotnet.csproj

COPY personapi-dotnet/ personapi-dotnet/
RUN dotnet publish personapi-dotnet/personapi-dotnet.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# La imagen base ya escucha en el 8080 y trae este usuario sin privilegios.
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "personapi-dotnet.dll"]
