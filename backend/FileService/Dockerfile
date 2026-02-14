FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["nuget.config", "."]
COPY [".editorconfig", "."]
COPY ["Directory.Packages.props", "."]

RUN dotnet nuget update source github \
    --store-password-in-clear-text \
    --configfile nuget.config

COPY ["FileService/", "FileService/"]

RUN dotnet restore "FileService/src/FileService.Web/FileService.Web.csproj"

RUN dotnet tool install --global dotnet-ef
ENV PATH="/root/.dotnet/tools:${PATH}"

WORKDIR "/src/FileService/src/FileService.Web"

RUN dotnet ef migrations bundle \
    --project "../FileService.Infrastructure.Postgres/FileService.Infrastructure.Postgres.csproj" \
    --startup-project "FileService.Web.csproj" \
    --output /app/efbundle \
    --configuration Release \
    --verbose \
    -- --configfile /src/nuget.config

RUN dotnet publish "FileService.Web.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

USER root

COPY --from=build /app/publish .
COPY --from=build /app/efbundle .
RUN chmod +x efbundle

USER app

EXPOSE 5201
ENTRYPOINT ["dotnet", "FileService.Web.dll"]
