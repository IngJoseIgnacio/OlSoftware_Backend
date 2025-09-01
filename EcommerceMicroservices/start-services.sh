#!/bin/bash
# Script para ejecutar todos los servicios en orden
echo "Iniciando Ecommerce Microservices..."

# Paso 1: Ejecutar UserService (puerto 5001)
echo -e "\n1. Iniciando UserService (puerto 5001)..."
gnome-terminal -- dotnet run --project src/UserService/UserService.csproj &

# Esperar 10 segundos
echo "Esperando 10 segundos para que UserService se inicie..."
sleep 10

# Paso 2: Ejecutar ProductService (puerto 5002)
echo -e "\n2. Iniciando ProductService (puerto 5002)..."
gnome-terminal -- dotnet run --project src/ProductService/ProductService.csproj &

# Esperar 10 segundos
echo "Esperando 10 segundos para que ProductService se inicie..."
sleep 10

# Paso 3: Ejecutar ApiGateway (puerto 5000)
echo -e "\n3. Iniciando ApiGateway (puerto 5000)..."
gnome-terminal -- dotnet run --project src/ApiGateway/ApiGateway.csproj &

echo -e "\n¡Todos los servicios se están iniciando! Verifica las ventanas de consola."
echo "UserService: https://localhost:5001"
echo "ProductService: https://localhost:5002"
echo "ApiGateway: https://localhost:5000"