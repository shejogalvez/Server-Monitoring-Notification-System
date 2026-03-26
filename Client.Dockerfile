# Use the official .NET SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies
COPY ["Client/Client.csproj", "Client/"]
COPY ["Common/Common.csproj", "Common/"]
RUN dotnet restore "Client/Client.csproj"

# Copy the rest of the source code
COPY . .

# Update workdir
WORKDIR "/src/Client"

# Build and publish the application
RUN dotnet publish "Client.csproj" -c Release -o /app/publish

# Use the official .NET runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Set the entry point
ENTRYPOINT ["dotnet", "Client.dll"]