FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /source

COPY src/ServiceOps.Web/ServiceOps.Web.csproj src/ServiceOps.Web/

RUN dotnet restore src/ServiceOps.Web/ServiceOps.Web.csproj

COPY src/ServiceOps.Web/ src/ServiceOps.Web/

RUN dotnet publish src/ServiceOps.Web/ServiceOps.Web.csproj -c Release -o /publish --no-restore


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "ServiceOps.Web.dll"]