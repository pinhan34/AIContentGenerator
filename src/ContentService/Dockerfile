# Use the official .NET SDK as the base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

# Use full SDK to build the project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Remove development settings before build
RUN find . -name "appsettings.Development.json" -type f -delete

# Copy project files and restore dependencies
COPY ["ContentService/ContentService.csproj", "ContentService/"]
COPY ["Shared/Shared.csproj", "Shared/"]
RUN dotnet restore "ContentService/ContentService.csproj"

# Copy only ContentService files first
COPY ContentService/ ContentService/
COPY Shared/ Shared/

# Remove development settings after copy
RUN find . -name "appsettings.Development.json" -type f -delete

# Build the project
WORKDIR "/src/ContentService"
RUN dotnet publish "ContentService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final image with runtime
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
COPY /src/ContentService/appsettings.json .  
ENTRYPOINT ["dotnet", "ContentService.dll"]
