# 1. Build mərhələsi
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Bütün layihə fayllarını (sln və csproj) axtararaq kopyalayırıq
COPY *.sln ./
# Əgər .csproj faylın alt qovluqdadırsa, bu komanda onu tapacaq
COPY **/*.csproj ./
# İndi bərpa (restore) edirik
RUN dotnet restore

# 2. Qalan hər şeyi kopyala
COPY . .
# Layihəni dərc et (Publish)
# QEYD: Əgər .csproj faylın "Avenora.Api" qovluğundadırsa, yolu ona görə yazmalısan
RUN dotnet publish -c Release -o out

# 3. Runtime mərhələsi
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .

# Render üçün port tənzimləməsi
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Layihənin adını düzgün yazmağından əmin ol (Avenora.Api.dll)
ENTRYPOINT ["dotnet", "Avenora.Api.dll"]
