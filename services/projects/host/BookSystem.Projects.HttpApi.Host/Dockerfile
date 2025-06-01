# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["services/projects/NuGet.Config", "services/projects/"]
COPY ["services/administration/NuGet.Config", "services/administration/"]
COPY ["services/projects/host/BookSystem.Projects.HttpApi.Host/BookSystem.Projects.HttpApi.Host.csproj", "services/projects/host/BookSystem.Projects.HttpApi.Host/"]
COPY ["shared/BookSystem.Microservice.Shared/BookSystem.Microservice.Shared.csproj", "shared/BookSystem.Microservice.Shared/"]
COPY ["services/administration/src/BookSystem.Administration.EntityFrameworkCore/BookSystem.Administration.EntityFrameworkCore.csproj", "services/administration/src/BookSystem.Administration.EntityFrameworkCore/"]
COPY ["shared/BookSystem.Shared/BookSystem.Shared.csproj", "shared/BookSystem.Shared/"]
COPY ["services/administration/src/BookSystem.Administration.Domain/BookSystem.Administration.Domain.csproj", "services/administration/src/BookSystem.Administration.Domain/"]
COPY ["services/administration/src/BookSystem.Administration.Domain.Shared/BookSystem.Administration.Domain.Shared.csproj", "services/administration/src/BookSystem.Administration.Domain.Shared/"]
COPY ["shared/BookSystem.Hosting.Shared/BookSystem.Hosting.Shared.csproj", "shared/BookSystem.Hosting.Shared/"]
COPY ["shared/BookSystem.ServiceDefaults/BookSystem.ServiceDefaults.csproj", "shared/BookSystem.ServiceDefaults/"]
COPY ["services/projects/src/BookSystem.Projects.HttpApi/BookSystem.Projects.HttpApi.csproj", "services/projects/src/BookSystem.Projects.HttpApi/"]
COPY ["services/projects/src/BookSystem.Projects.Application.Contracts/BookSystem.Projects.Application.Contracts.csproj", "services/projects/src/BookSystem.Projects.Application.Contracts/"]
COPY ["services/projects/src/BookSystem.Projects.Domain.Shared/BookSystem.Projects.Domain.Shared.csproj", "services/projects/src/BookSystem.Projects.Domain.Shared/"]
COPY ["services/projects/src/BookSystem.Projects.Application/BookSystem.Projects.Application.csproj", "services/projects/src/BookSystem.Projects.Application/"]
COPY ["services/projects/src/BookSystem.Projects.Domain/BookSystem.Projects.Domain.csproj", "services/projects/src/BookSystem.Projects.Domain/"]
COPY ["services/projects/src/BookSystem.Projects.EntityFrameworkCore/BookSystem.Projects.EntityFrameworkCore.csproj", "services/projects/src/BookSystem.Projects.EntityFrameworkCore/"]
RUN dotnet restore "./services/projects/host/BookSystem.Projects.HttpApi.Host/BookSystem.Projects.HttpApi.Host.csproj"
COPY . .
WORKDIR "/src/services/projects/host/BookSystem.Projects.HttpApi.Host"
RUN dotnet build "./BookSystem.Projects.HttpApi.Host.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BookSystem.Projects.HttpApi.Host.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BookSystem.Projects.HttpApi.Host.dll"]