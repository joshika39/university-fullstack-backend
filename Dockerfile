FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY CardTrader/ CardTrader/
RUN dotnet publish CardTrader/CardTrader.WebApi/CardTrader.WebApi.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Production
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "CardTrader.WebApi.dll"]
