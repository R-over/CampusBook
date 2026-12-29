FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY CampusBook.Api/CampusBook.Api.csproj CampusBook.Api/
RUN dotnet restore CampusBook.Api/CampusBook.Api.csproj
COPY CampusBook.Api/ CampusBook.Api/
RUN dotnet publish CampusBook.Api/CampusBook.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Builds a standalone executable that applies the EF Core migrations
FROM build AS bundle
RUN dotnet tool install dotnet-ef --version 8.0.13 --tool-path /tools


RUN Jwt__Key=design-time-only-placeholder-key-000000 \
    /tools/dotnet-ef migrations bundle --project CampusBook.Api --configuration Release --output /app/efbundle

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS migrator
WORKDIR /app
COPY --from=bundle /app/efbundle .
USER $APP_UID
ENTRYPOINT ["./efbundle"]

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "CampusBook.Api.dll"]
