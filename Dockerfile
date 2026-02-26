FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

COPY ["FraudDetection.API/FraudDetection.API.csproj", "FraudDetection.API/"]
RUN dotnet restore "FraudDetection.API/FraudDetection.API.csproj"

COPY . .
RUN dotnet build "FraudDetection.API/FraudDetection.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FraudDetection.API/FraudDetection.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 80
EXPOSE 443

ENTRYPOINT ["dotnet", "FraudDetection.API.dll"]
