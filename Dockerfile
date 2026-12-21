FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Demographic/Demographic.csproj src/Demographic/
COPY src/Demographic.FileOperations/Demographic.FileOperations.csproj src/Demographic.FileOperations/
COPY src/Demographic.Exec/Demographic.Exec.csproj src/Demographic.Exec/
RUN dotnet restore src/Demographic.Exec/Demographic.Exec.csproj

COPY src/ src/
RUN dotnet publish src/Demographic.Exec/Demographic.Exec.csproj \
    --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Demographic.Exec.dll"]
