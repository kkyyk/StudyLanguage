# Multi-stage build for StudyLanguage API
# T079: 多階段建置最佳化 Docker image 大小

# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 複製專案檔並還原相依性（利用 Docker cache）
COPY ["src/StudyLanguage.Core/StudyLanguage.Core.csproj", "src/StudyLanguage.Core/"]
COPY ["src/StudyLanguage.Infrastructure/StudyLanguage.Infrastructure.csproj", "src/StudyLanguage.Infrastructure/"]
COPY ["src/StudyLanguage.Api/StudyLanguage.Api.csproj", "src/StudyLanguage.Api/"]
COPY ["StudyLanguage.sln", "."]
RUN dotnet restore "src/StudyLanguage.Api/StudyLanguage.Api.csproj"

# 複製所有原始碼
COPY . .

# 建置專案
WORKDIR "/src/src/StudyLanguage.Api"
RUN dotnet build "StudyLanguage.Api.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "StudyLanguage.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# 設定非 root 使用者（安全性最佳實踐）
RUN adduser --disabled-password --gecos '' appuser
USER appuser

# 複製發布的應用程式
COPY --from=publish /app/publish .

# 暴露連接埠
EXPOSE 8080

# 設定環境變數
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# 健康檢查
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# 啟動應用程式
ENTRYPOINT ["dotnet", "StudyLanguage.Api.dll"]
