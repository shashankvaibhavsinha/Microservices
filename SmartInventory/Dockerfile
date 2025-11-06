# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Copy certificate into a fixed path inside the container
COPY certs/devcert.pfx /https/devcert.pfx

# Tell Kestrel to listen on both HTTPS (8080)
#ENV ASPNETCORE_URLS="https://+:8080"

# Point Kestrel to the certificate
ENV ASPNETCORE_Kestrel__Certificates__Default__Path=/https/devcert.pfx
ENV ASPNETCORE_Kestrel__Certificates__Default__Password=P@ssw0rd!

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["SmartInventory/ServiceAuth.csproj", "SmartInventory/"]
RUN dotnet restore "./SmartInventory/ServiceAuth.csproj"
COPY . .
WORKDIR "/src/SmartInventory"
RUN dotnet build "./ServiceAuth.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ServiceAuth.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ServiceAuth.dll"]