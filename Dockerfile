# 1. SDK-nı yüklə (Build mərhələsi)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# 2. Layihə fayllarını kopyala və bərpa et (Restore)
COPY *.sln .
COPY *.csproj ./
RUN dotnet restore

# 3. Qalan hər şeyi kopyala və layihəni dərc et (Publish)
COPY . .
RUN dotnet publish -c Release -o out

# 4. İşlək mühit (Runtime) yarat
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .

# Render-in sənə verdiyi portu istifadə et
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "Avenora.Api.dll"]
