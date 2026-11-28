FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DevLabBlog.WebApi/DevLabBlog.WebApi.csproj", "DevLabBlog.WebApi/"]
COPY ["DevLabBlog.Infrastructure/DevLabBlog.Infrastructure.csproj", "DevLabBlog.Infrastructure/"]
COPY ["DevLabBlog.Core/DevLabBlog.Core.csproj", "DevLabBlog.Core/"]
RUN dotnet restore "DevLabBlog.WebApi/DevLabBlog.WebApi.csproj"
COPY . .
WORKDIR "/src/DevLabBlog.WebApi"
RUN dotnet build "DevLabBlog.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "DevLabBlog.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DevLabBlog.WebApi.dll"]
