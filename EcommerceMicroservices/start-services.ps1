# Script para ejecutar todos los servicios en orden
Write-Host "Iniciando Ecommerce Microservices..." -ForegroundColor Green

# Paso 1: Ejecutar UserService (puerto 5001)
Write-Host "`n1. Iniciando UserService (puerto 5001)..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --project src/UserService/UserService.csproj" -WindowStyle Normal

# Esperar 10 segundos para que UserService se inicie
Write-Host "Esperando 10 segundos para que UserService se inicie..." -ForegroundColor Gray
Start-Sleep -Seconds 10

# Paso 2: Ejecutar ProductService (puerto 5002)
Write-Host "`n2. Iniciando ProductService (puerto 5002)..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --project src/ProductService/ProductService.csproj" -WindowStyle Normal

# Esperar 10 segundos para que ProductService se inicie
Write-Host "Esperando 10 segundos para que ProductService se inicie..." -ForegroundColor Gray
Start-Sleep -Seconds 10

# Paso 3: Ejecutar ApiGateway (puerto 5000)
Write-Host "`n3. Iniciando ApiGateway (puerto 5000)..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --project src/ApiGateway/ApiGateway.csproj" -WindowStyle Normal

Write-Host "`n¡Todos los servicios se están iniciando! Verifica las ventanas de consola." -ForegroundColor Green
Write-Host "UserService: https://localhost:5001" -ForegroundColor Cyan
Write-Host "ProductService: https://localhost:5002" -ForegroundColor Cyan
Write-Host "ApiGateway: https://localhost:5000" -ForegroundColor Cyan