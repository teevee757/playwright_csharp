# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["PlaywrightTestFramework.sln", "./"]
COPY ["demo/DemoApp.Web/DemoApp.Web.csproj", "demo/DemoApp.Web/"]
COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]

# Restore dependencies
RUN dotnet restore "demo/DemoApp.Web/DemoApp.Web.csproj"

# Copy source code
COPY . .

# Build the application
WORKDIR "/src/demo/DemoApp.Web"
RUN dotnet build "DemoApp.Web.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "DemoApp.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "DemoApp.Web.dll"]
