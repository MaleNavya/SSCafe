
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy complete solution
COPY . .

# Restore API Gateway
RUN dotnet restore "SSCafe.APIGateway/SSCafe.APIGateway.csproj"

# Publish API Gateway
RUN dotnet publish "SSCafe.APIGateway/SSCafe.APIGateway.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

# Render web service port
ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "SSCafe.APIGateway.dll"]
