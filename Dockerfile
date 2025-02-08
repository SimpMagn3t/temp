# Use the official image as a base for runtime
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80

# Use the SDK image to build the project
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# Copy the .csproj file from the root of the project
COPY DirectoryManagement.csproj ./

# Restore dependencies
RUN dotnet restore DirectoryManagement.csproj

# Copy the rest of the source code into the container
COPY . ./

# Publish the app to the /app/publish folder
RUN dotnet publish DirectoryManagement.csproj -c Release -o /app/publish

# Final image: use the runtime image to deploy
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DirectoryManagement.dll"]
