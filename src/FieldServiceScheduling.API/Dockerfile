FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/FieldServiceScheduling.API/FieldServiceScheduling.API.csproj", "src/FieldServiceScheduling.API/"]
COPY ["src/FieldServiceScheduling.Application/FieldServiceScheduling.Application.csproj", "src/FieldServiceScheduling.Application/"]
COPY ["src/FieldServiceScheduling.Infrastructure/FieldServiceScheduling.Infrastructure.csproj", "src/FieldServiceScheduling.Infrastructure/"]
COPY ["src/FieldServiceScheduling.Domain/FieldServiceScheduling.Domain.csproj", "src/FieldServiceScheduling.Domain/"]
COPY ["Directory.Build.props", "."]

RUN dotnet restore "src/FieldServiceScheduling.API/FieldServiceScheduling.API.csproj"

COPY . .
RUN dotnet build "src/FieldServiceScheduling.API/FieldServiceScheduling.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "src/FieldServiceScheduling.API/FieldServiceScheduling.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FieldServiceScheduling.API.dll"]
