# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the solution and project files
COPY ../OMDBackend/solution1/solution1.sln .
COPY ../OMDBackend/solution1/OnlineMedDonation/OnlineMedDonation.csproj ./OnlineMedDonation/

# Restore dependencies
RUN dotnet restore

# Copy the rest of the source code
COPY ../OMDBackend/solution1/ ./ 

# Build and publish the application
WORKDIR /src/OnlineMedDonation
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy the published output from build stage
COPY --from=build /app/publish .

# Expose the port your app listens on
EXPOSE 80

# Run the app
ENTRYPOINT ["dotnet", "OnlineMedDonation.dll"]
