# Stage 1: Build Vue frontend
FROM node:22-alpine AS frontend-build
WORKDIR /app/HuMotivatoren.Web
COPY src/HuMotivatoren.Web/package.json src/HuMotivatoren.Web/package-lock.json* ./
RUN npm install
COPY src/HuMotivatoren.Web/ ./
RUN npm run build

# Stage 2: Build .NET backend
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build
WORKDIR /src
COPY HuMotivatoren.slnx ./
COPY src/HuMotivatoren.Api/HuMotivatoren.Api.csproj src/HuMotivatoren.Api/
COPY src/HuMotivatoren.Core/HuMotivatoren.Core.csproj src/HuMotivatoren.Core/
COPY src/HuMotivatoren.Tests.Unit/HuMotivatoren.Tests.Unit.csproj src/HuMotivatoren.Tests.Unit/
COPY src/HuMotivatoren.Tests.Integration/HuMotivatoren.Tests.Integration.csproj src/HuMotivatoren.Tests.Integration/
RUN dotnet restore src/HuMotivatoren.Api/HuMotivatoren.Api.csproj
COPY . .
RUN dotnet publish src/HuMotivatoren.Api/HuMotivatoren.Api.csproj -c Release -o /app/publish --no-restore

# Stage 3: Runtime — one container serves API and SPA
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=backend-build /app/publish ./
COPY --from=frontend-build /app/HuMotivatoren.Web/dist ./wwwroot

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "HuMotivatoren.Api.dll"]
