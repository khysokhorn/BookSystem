# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
USER $APP_UID
WORKDIR /app


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["services/administration/NuGet.Config", "services/administration/"]
COPY ["services/identity/NuGet.Config", "services/identity/"]
COPY ["services/projects/NuGet.Config", "services/projects/"]
COPY ["services/saas/NuGet.Config", "services/saas/"]
COPY ["shared/BookSystem.DbMigrator/BookSystem.DbMigrator.csproj", "shared/BookSystem.DbMigrator/"]
COPY ["services/administration/src/BookSystem.Administration.Application.Contracts/BookSystem.Administration.Application.Contracts.csproj", "services/administration/src/BookSystem.Administration.Application.Contracts/"]
COPY ["services/administration/src/BookSystem.Administration.Domain.Shared/BookSystem.Administration.Domain.Shared.csproj", "services/administration/src/BookSystem.Administration.Domain.Shared/"]
COPY ["services/administration/src/BookSystem.Administration.EntityFrameworkCore/BookSystem.Administration.EntityFrameworkCore.csproj", "services/administration/src/BookSystem.Administration.EntityFrameworkCore/"]
COPY ["shared/BookSystem.Shared/BookSystem.Shared.csproj", "shared/BookSystem.Shared/"]
COPY ["services/administration/src/BookSystem.Administration.Domain/BookSystem.Administration.Domain.csproj", "services/administration/src/BookSystem.Administration.Domain/"]
COPY ["services/identity/src/BookSystem.IdentityService.Application.Contracts/BookSystem.IdentityService.Application.Contracts.csproj", "services/identity/src/BookSystem.IdentityService.Application.Contracts/"]
COPY ["services/identity/src/BookSystem.IdentityService.Domain.Shared/BookSystem.IdentityService.Domain.Shared.csproj", "services/identity/src/BookSystem.IdentityService.Domain.Shared/"]
COPY ["services/identity/src/BookSystem.IdentityService.EntityFrameworkCore/BookSystem.IdentityService.EntityFrameworkCore.csproj", "services/identity/src/BookSystem.IdentityService.EntityFrameworkCore/"]
COPY ["services/identity/src/BookSystem.IdentityService.Domain/BookSystem.IdentityService.Domain.csproj", "services/identity/src/BookSystem.IdentityService.Domain/"]
COPY ["services/projects/src/BookSystem.Projects.Application.Contracts/BookSystem.Projects.Application.Contracts.csproj", "services/projects/src/BookSystem.Projects.Application.Contracts/"]
COPY ["services/projects/src/BookSystem.Projects.Domain.Shared/BookSystem.Projects.Domain.Shared.csproj", "services/projects/src/BookSystem.Projects.Domain.Shared/"]
COPY ["services/projects/src/BookSystem.Projects.EntityFrameworkCore/BookSystem.Projects.EntityFrameworkCore.csproj", "services/projects/src/BookSystem.Projects.EntityFrameworkCore/"]
COPY ["services/projects/src/BookSystem.Projects.Domain/BookSystem.Projects.Domain.csproj", "services/projects/src/BookSystem.Projects.Domain/"]
COPY ["services/saas/src/BookSystem.SaaS.Application.Contracts/BookSystem.SaaS.Application.Contracts.csproj", "services/saas/src/BookSystem.SaaS.Application.Contracts/"]
COPY ["services/saas/src/BookSystem.SaaS.Domain.Shared/BookSystem.SaaS.Domain.Shared.csproj", "services/saas/src/BookSystem.SaaS.Domain.Shared/"]
COPY ["services/saas/src/BookSystem.SaaS.EntityFrameworkCore/BookSystem.SaaS.EntityFrameworkCore.csproj", "services/saas/src/BookSystem.SaaS.EntityFrameworkCore/"]
COPY ["services/saas/src/BookSystem.SaaS.Domain/BookSystem.SaaS.Domain.csproj", "services/saas/src/BookSystem.SaaS.Domain/"]
COPY ["shared/BookSystem.Microservice.Shared/BookSystem.Microservice.Shared.csproj", "shared/BookSystem.Microservice.Shared/"]
COPY ["shared/BookSystem.Hosting.Shared/BookSystem.Hosting.Shared.csproj", "shared/BookSystem.Hosting.Shared/"]
COPY ["shared/BookSystem.ServiceDefaults/BookSystem.ServiceDefaults.csproj", "shared/BookSystem.ServiceDefaults/"]
RUN dotnet restore "./shared/BookSystem.DbMigrator/BookSystem.DbMigrator.csproj"
COPY . .
WORKDIR "/src/shared/BookSystem.DbMigrator"
RUN dotnet build "./BookSystem.DbMigrator.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BookSystem.DbMigrator.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BookSystem.DbMigrator.dll"]