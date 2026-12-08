FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
ENV ASPNETCORE_HTTP_PORTS=80
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/EnglishLearning.Api/EnglishLearning.Api.csproj", "src/EnglishLearning.Api/"]
COPY ["src/EnglishLearning.Application/EnglishLearning.Application.csproj", "src/EnglishLearning.Application/"]
COPY ["src/EnglishLearning.Domain/EnglishLearning.Domain.csproj", "src/EnglishLearning.Domain/"]
COPY ["src/EnglishLearning.Infrastructure/EnglishLearning.Infrastructure.csproj", "src/EnglishLearning.Infrastructure/"]
COPY ["src/EnglishLearning.Core/EnglishLearning.Core.csproj", "src/EnglishLearning.Core/"]
RUN dotnet restore "src/EnglishLearning.Api/EnglishLearning.Api.csproj"
COPY . .
WORKDIR "/src/src/EnglishLearning.Api"
RUN dotnet build "EnglishLearning.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EnglishLearning.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EnglishLearning.Api.dll"]
