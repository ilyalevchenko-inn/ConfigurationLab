FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ConfigurationLab.Api/ConfigurationLab.Api.csproj ConfigurationLab.Api/

RUN dotnet restore ConfigurationLab.Api/ConfigurationLab.Api.csproj

COPY . .

RUN dotnet publish ConfigurationLab.Api/ConfigurationLab.Api.csproj -c Release -o /app/publish --no-restore


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "ConfigurationLab.Api.dll"]