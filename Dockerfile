FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["BateriasLogar/BateriasLogar.csproj", "BateriasLogar/"]
RUN dotnet restore "BateriasLogar/BateriasLogar.csproj"

COPY . .
WORKDIR /src/BateriasLogar
RUN dotnet publish "BateriasLogar.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 10000
USER $APP_UID
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BateriasLogar.dll"]
