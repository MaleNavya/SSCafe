
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore SSCafe.APIGateway/SSCafe.APIGateway.csproj

RUN dotnet publish SSCafe.APIGateway/SSCafe.APIGateway.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

# Copy production Ocelot configuration
COPY SSCafe.APIGateway/ocelot.production.json /app/ocelot.production.json

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "SSCafe.APIGateway.dll"]
