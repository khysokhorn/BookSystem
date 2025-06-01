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
COPY ["services/identity/NuGet.Config", "services/identity/"]
COPY ["services/administration/NuGet.Config", "services/administration/"]
COPY ["services/saas/NuGet.Config", "services/saas/"]
COPY ["services/identity/host/BookSystem.IdentityService.HttpApi.Host/BookSystem.IdentityService.HttpApi.Host.csproj", "services/identity/host/BookSystem.IdentityService.HttpApi.Host/"]
COPY ["shared/BookSystem.Microservice.Shared/BookSystem.Microservice.Shared.csproj", "shared/BookSystem.Microservice.Shared/"]
COPY ["services/administration/src/BookSystem.Administration.EntityFrameworkCore/BookSystem.Administration.EntityFrameworkCore.csproj", "services/administration/src/BookSystem.Administration.EntityFrameworkCore/"]
COPY ["shared/BookSystem.Shared/BookSystem.Shared.csproj", "shared/BookSystem.Shared/"]
COPY ["services/administration/src/BookSystem.Administration.Domain/BookSystem.Administration.Domain.csproj", "services/administration/src/BookSystem.Administration.Domain/"]
COPY ["services/administration/src/BookSystem.Administration.Domain.Shared/BookSystem.Administration.Domain.Shared.csproj", "services/administration/src/BookSystem.Administration.Domain.Shared/"]
COPY ["shared/BookSystem.Hosting.Shared/BookSystem.Hosting.Shared.csproj", "shared/BookSystem.Hosting.Shared/"]
COPY ["shared/BookSystem.ServiceDefaults/BookSystem.ServiceDefaults.csproj", "shared/BookSystem.ServiceDefaults/"]
COPY ["services/saas/src/BookSystem.SaaS.EntityFrameworkCore/BookSystem.SaaS.EntityFrameworkCore.csproj", "services/saas/src/BookSystem.SaaS.EntityFrameworkCore/"]
COPY ["services/saas/src/BookSystem.SaaS.Domain/BookSystem.SaaS.Domain.csproj", "services/saas/src/BookSystem.SaaS.Domain/"]
COPY ["services/saas/src/BookSystem.SaaS.Domain.Shared/BookSystem.SaaS.Domain.Shared.csproj", "services/saas/src/BookSystem.SaaS.Domain.Shared/"]
COPY ["services/identity/src/BookSystem.IdentityService.HttpApi/BookSystem.IdentityService.HttpApi.csproj", "services/identity/src/BookSystem.IdentityService.HttpApi/"]
COPY ["services/identity/src/BookSystem.IdentityService.Application.Contracts/BookSystem.IdentityService.Application.Contracts.csproj", "services/identity/src/BookSystem.IdentityService.Application.Contracts/"]
COPY ["services/identity/src/BookSystem.IdentityService.Domain.Shared/BookSystem.IdentityService.Domain.Shared.csproj", "services/identity/src/BookSystem.IdentityService.Domain.Shared/"]
COPY ["services/identity/src/BookSystem.IdentityService.Application/BookSystem.IdentityService.Application.csproj", "services/identity/src/BookSystem.IdentityService.Application/"]
COPY ["services/identity/src/BookSystem.IdentityService.Domain/BookSystem.IdentityService.Domain.csproj", "services/identity/src/BookSystem.IdentityService.Domain/"]
COPY ["services/identity/src/BookSystem.IdentityService.EntityFrameworkCore/BookSystem.IdentityService.EntityFrameworkCore.csproj", "services/identity/src/BookSystem.IdentityService.EntityFrameworkCore/"]
RUN dotnet restore "./services/identity/host/BookSystem.IdentityService.HttpApi.Host/BookSystem.IdentityService.HttpApi.Host.csproj"
COPY . .
WORKDIR "/src/services/identity/host/BookSystem.IdentityService.HttpApi.Host"
RUN dotnet build "./BookSystem.IdentityService.HttpApi.Host.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BookSystem.IdentityService.HttpApi.Host.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BookSystem.IdentityService.HttpApi.Host.dll"]