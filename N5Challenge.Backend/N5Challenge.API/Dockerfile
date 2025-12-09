FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["N5Challenge.Backend/N5Challenge.API/N5Challenge.API.csproj", "N5Challenge.Backend/N5Challenge.API/"]
COPY ["N5Challenge.Backend/N5Challenge.Application/N5Challenge.Application.csproj", "N5Challenge.Backend/N5Challenge.Application/"]
COPY ["N5Challenge.Backend/N5Challenge.Domain/N5Challenge.Domain.csproj", "N5Challenge.Backend/N5Challenge.Domain/"]
COPY ["N5Challenge.Backend/N5Challenge.Infrastructure/N5Challenge.Infrastructure.csproj", "N5Challenge.Backend/N5Challenge.Infrastructure/"]
RUN dotnet restore "N5Challenge.Backend/N5Challenge.API/N5Challenge.API.csproj"
COPY . .
WORKDIR "/src/N5Challenge.Backend/N5Challenge.API"
RUN dotnet build "N5Challenge.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "N5Challenge.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "N5Challenge.API.dll"]
