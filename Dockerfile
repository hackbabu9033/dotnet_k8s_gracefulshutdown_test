FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TestApplication/TestApplication/", "project/"]
RUN dotnet restore "project/TestApplication.csproj"
RUN dotnet build "project/TestApplication.csproj" -c Release -o /app/build

FROM build AS publish
WORKDIR "/src/project"
RUN dotnet publish "TestApplication.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
# 安裝 procps 以獲得 ps 命令
RUN apt-get update && apt-get install -y procps && rm -rf
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TestApplication.dll"]