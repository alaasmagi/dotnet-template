FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY Application/Application.csproj Application/
COPY Contracts/Contracts.csproj Contracts/
COPY DataAccess/DataAccess.csproj DataAccess/
COPY Domain/Domain.csproj Domain/
COPY DTO/DTO.csproj DTO/
COPY External/External.csproj External/
COPY Web/Web.csproj Web/
RUN dotnet restore Web/Web.csproj

COPY . .
RUN dotnet publish Web/Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "Web.dll"]
