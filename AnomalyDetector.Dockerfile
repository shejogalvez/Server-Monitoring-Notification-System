# Use the official .NET SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies
COPY ["AnomalyDetector/AnomalyDetector.csproj", "AnomalyDetector/"]
COPY ["Common/Common.csproj", "Common/"]
COPY ["AnomalyDetector.Db/AnomalyDetector.Db.csproj", "AnomalyDetector.Db/"]
RUN dotnet restore "AnomalyDetector/AnomalyDetector.csproj"

# Copy the rest of the source code
COPY . .

# Update workdir
WORKDIR "/src/AnomalyDetector"

# Build and publish the application
RUN dotnet publish "AnomalyDetector.csproj" -c Release -o /app/publish

# Use the official ASP.NET runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Expose the port the app runs on
EXPOSE 80

# Set the entry point
ENTRYPOINT ["dotnet", "AnomalyDetector.dll"]