# MediCare — ASP.NET Core MVC (.NET 8)
# Build:  docker build -t medicare .
# Run:    docker run -p 8080:8080 \
#           -e ConnectionStrings__DefaultConnection="<sql-server-connection-string>" \
#           -e Seed__AdminPassword="<strong-password>" \
#           -e ASPNETCORE_ENVIRONMENT=Production \
#           medicare
# The app applies EF Core migrations on startup (relational databases
# only) and then seeds roles + catalogue data. Demo doctors/patients
# are Development-only and are not seeded in Production.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY MediCare.sln ./
COPY src/MediCare.Web/MediCare.Web.csproj src/MediCare.Web/
COPY src/MediCare.Services/MediCare.Services.csproj src/MediCare.Services/
COPY src/MediCare.Data/MediCare.Data.csproj src/MediCare.Data/
COPY tests/MediCare.Tests/MediCare.Tests.csproj tests/MediCare.Tests/
RUN dotnet restore MediCare.sln
COPY . .
RUN dotnet publish src/MediCare.Web/MediCare.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MediCare.Web.dll"]
