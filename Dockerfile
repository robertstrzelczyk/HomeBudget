FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY NuGet.config ./
COPY src/HomeBudget/HomeBudget.csproj src/HomeBudget/
RUN dotnet restore src/HomeBudget/HomeBudget.csproj

COPY . .
RUN dotnet publish src/HomeBudget/HomeBudget.csproj -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "HomeBudget.dll"]
