#!/bin/bash
echo "Starting IngresoSolution services..."

# UserService
echo "Starting UserService on port 5001..."
dotnet run --project src/UserService/UserService.csproj --urls=https://localhost:5001 &

# ProductService
echo "Starting ProductService on port 5002..."
dotnet run --project src/ProductService/ProductService.csproj --urls=https://localhost:5002 &

# ApiGateway
echo "Starting ApiGateway on port 5000..."
dotnet run --project src/ApiGateway/ApiGateway.csproj --urls=https://localhost:5000 &

# BlazorApp
echo "Starting BlazorApp on port 5003..."
dotnet run --project src/BlazorApp/BlazorApp.csproj --urls=http://localhost:5003 &

echo "All services started!"
echo "API Gateway: https://localhost:5000"
echo "UserService: https://localhost:5001"
echo "ProductService: https://localhost:5002"
echo "BlazorApp: http://localhost:5003"
echo "Swagger: https://localhost:5000/swagger"