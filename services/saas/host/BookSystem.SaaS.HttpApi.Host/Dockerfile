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
COPY ["services/saas/NuGet.Config", "services/saas/"]
COPY ["services/administration/NuGet.Config", "services/administration/"]
COPY ["services/saas/host/BookSystem.SaaS.HttpApi.Host/BookSystem.SaaS.HttpApi.Host.csproj", "services/saas/host/BookSystem.SaaS.HttpApi.Host/"]
COPY ["shared/BookSystem.Microservice.Shared/BookSystem.Microservice.Shared.csproj", "shared/BookSystem.Microservice.Shared/"]
COPY ["services/administration/src/BookSystem.Administration.EntityFrameworkCore/BookSystem.Administration.EntityFrameworkCore.csproj", "services/administration/src/BookSystem.Administration.EntityFrameworkCore/"]
COPY ["shared/BookSystem.Shared/BookSystem.Shared.csproj", "shared/BookSystem.Shared/"]
COPY ["services/administration/src/BookSystem.Administration.Domain/BookSystem.Administration.Domain.csproj", "services/administration/src/BookSystem.Administration.Domain/"]
COPY ["services/administration/src/BookSystem.Administration.Domain.Shared/BookSystem.Administration.Domain.Shared.csproj", "services/administration/src/BookSystem.Administration.Domain.Shared/"]
COPY ["shared/BookSystem.Hosting.Shared/BookSystem.Hosting.Shared.csproj", "shared/BookSystem.Hosting.Shared/"]
COPY ["shared/BookSystem.ServiceDefaults/BookSystem.ServiceDefaults.csproj", "shared/BookSystem.ServiceDefaults/"]
COPY ["services/saas/src/BookSystem.SaaS.HttpApi/BookSystem.SaaS.HttpApi.csproj", "services/saas/src/BookSystem.SaaS.HttpApi/"]
COPY ["services/saas/src/BookSystem.SaaS.Application.Contracts/BookSystem.SaaS.Application.Contracts.csproj", "services/saas/src/BookSystem.SaaS.Application.Contracts/"]
COPY ["services/administration/src/BookSystem.Administration.Application.Contracts/BookSystem.Administration.Application.Contracts.csproj", "services/administration/src/BookSystem.Administration.Application.Contracts/"]
COPY ["services/saas/src/BookSystem.SaaS.Domain.Shared/BookSystem.SaaS.Domain.Shared.csproj", "services/saas/src/BookSystem.SaaS.Domain.Shared/"]
COPY ["services/saas/src/BookSystem.SaaS.Application/BookSystem.SaaS.Application.csproj", "services/saas/src/BookSystem.SaaS.Application/"]
COPY ["services/administration/src/BookSystem.Administration.Application/BookSystem.Administration.Application.csproj", "services/administration/src/BookSystem.Administration.Application/"]
COPY ["services/saas/src/BookSystem.SaaS.Domain/BookSystem.SaaS.Domain.csproj", "services/saas/src/BookSystem.SaaS.Domain/"]
COPY ["services/saas/src/BookSystem.SaaS.EntityFrameworkCore/BookSystem.SaaS.EntityFrameworkCore.csproj", "services/saas/src/BookSystem.SaaS.EntityFrameworkCore/"]
RUN dotnet restore "./services/saas/host/BookSystem.SaaS.HttpApi.Host/BookSystem.SaaS.HttpApi.Host.csproj"
COPY . .
WORKDIR "/src/services/saas/host/BookSystem.SaaS.HttpApi.Host"
RUN dotnet build "./BookSystem.SaaS.HttpApi.Host.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BookSystem.SaaS.HttpApi.Host.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BookSystem.SaaS.HttpApi.Host.dll"]