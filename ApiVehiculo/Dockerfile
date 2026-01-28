FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 5081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["ApiVehiculo.csproj", "./"]
RUN dotnet restore "ApiVehiculo.csproj"
COPY . .
RUN dotnet build "ApiVehiculo.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ApiVehiculo.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ApiVehiculo.dll"]