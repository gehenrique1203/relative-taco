# Use the official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy csproj and restore as distinct layers to leverage Docker layer caching
COPY src/TaskService/*.sln .
COPY src/TaskService/FocusPulse.TaskService.Domain/*.csproj ./FocusPulse.TaskService.Domain/
COPY src/TaskService/FocusPulse.TaskService.Application/*.csproj ./FocusPulse.TaskService.Application/
COPY src/TaskService/FocusPulse.TaskService.Infrastructure/*.csproj ./FocusPulse.TaskService.Infrastructure/
COPY src/TaskService/FocusPulse.TaskService.Presentation/*.csproj ./FocusPulse.TaskService.Presentation/

# Restore dependencies
RUN dotnet restore

# Copy everything else and build the app
COPY src/TaskService/. .
WORKDIR /app/FocusPulse.TaskService.Presentation
RUN dotnet publish -c Release -o out

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/FocusPulse.TaskService.Presentation/out .
ENTRYPOINT ["dotnet", "FocusPulse.TaskService.Presentation.dll"]
