Write-Host "=== INICIO SIMPLE DE MICROSERVICIOS ===" -ForegroundColor Green

# Iniciar UserService
Write-Host "`n1. 🚀 Iniciando UserService en puerto 5001..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --project src/UserService/UserService.csproj --urls=https://localhost:5001" -WindowStyle Normal

Start-Sleep -Seconds 10

# Iniciar ProductService
Write-Host "`n2. 🚀 Iniciando ProductService en puerto 5002..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --project src/ProductService/ProductService.csproj --urls=https://localhost:5002" -WindowStyle Normal

Start-Sleep -Seconds 10

# Iniciar ApiGateway
Write-Host "`n3. 🚀 Iniciando ApiGateway en puerto 5004..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --project src/ApiGateway/ApiGateway.csproj --urls=https://localhost:5004" -WindowStyle Normal

Write-Host "`n🎉 Servicios iniciados en ventanas separadas!" -ForegroundColor Green