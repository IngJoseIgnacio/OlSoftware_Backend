# Script para ejecutar todos los servicios de IngresoSolution con los puertos correctos
Write-Host "=== INICIANDO SERVICIOS INGRESOSOLUTION ===" -ForegroundColor Green
Write-Host ""

# Verificar que estamos en el directorio correcto
$solutionRoot = Get-Location
Write-Host "Directorio actual: $solutionRoot" -ForegroundColor Yellow

# Verificar que los proyectos existen
$projects = @(
    "src/UserService/UserService.csproj",
    "src/ProductService/ProductService.csproj", 
    "src/ApiGateway/ApiGateway.csproj",
    "src/BlazorApp/BlazorApp.csproj"
)

foreach ($project in $projects) {
    if (-not (Test-Path $project)) {
        Write-Host "ERROR: No se encuentra el proyecto $project" -ForegroundColor Red
        Write-Host "Asegúrate de estar en el directorio raíz de la solución" -ForegroundColor Red
        exit 1
    }
}

# Matar procesos existentes en los puertos
Write-Host "Cerrando procesos existentes en puertos 7031, 7080, 7271, 5003..." -ForegroundColor Yellow
Get-NetTCPConnection -LocalPort 7031,7080,7271,5003 -ErrorAction SilentlyContinue | ForEach-Object {
    Stop-Process -Id $_.OwningProcess -Force -ErrorAction SilentlyContinue
}
Start-Sleep -Seconds 2

# Iniciar UserService en puerto 7080
Write-Host "`nIniciando UserService en puerto 7080..." -ForegroundColor Cyan
$userServiceProcess = Start-Process -PassThru -NoNewWindow -FilePath "dotnet" -ArgumentList "run --project src/UserService/UserService.csproj --urls=https://localhost:7080"

# Esperar a que UserService se inicie
Write-Host "Esperando a que UserService se inicie..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

# Iniciar ProductService en puerto 7271  
Write-Host "`nIniciando ProductService en puerto 7271..." -ForegroundColor Cyan
$productServiceProcess = Start-Process -PassThru -NoNewWindow -FilePath "dotnet" -ArgumentList "run --project src/ProductService/ProductService.csproj --urls=https://localhost:7271"

# Esperar a que ProductService se inicie
Write-Host "Esperando a que ProductService se inicie..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

# Iniciar ApiGateway en puerto 7031
Write-Host "`nIniciando ApiGateway en puerto 7031..." -ForegroundColor Cyan
$apiGatewayProcess = Start-Process -PassThru -NoNewWindow -FilePath "dotnet" -ArgumentList "run --project src/ApiGateway/ApiGateway.csproj --urls=https://localhost:7031"

# Esperar a que ApiGateway se inicie
Write-Host "Esperando a que ApiGateway se inicie..." -ForegroundColor Yellow
Start-Sleep -Seconds 8

# Iniciar BlazorApp en puerto 5003
Write-Host "`nIniciando BlazorApp en puerto 5003..." -ForegroundColor Cyan
$blazorAppProcess = Start-Process -PassThru -NoNewWindow -FilePath "dotnet" -ArgumentList "run --project src/BlazorApp/BlazorApp.csproj --urls=http://localhost:5003"

# Esperar a que todos los servicios se inicien completamente
Write-Host "`nEsperando a que todos los servicios se inicien completamente..." -ForegroundColor Yellow
Start-Sleep -Seconds 10

# Mostrar información de los servicios
Write-Host "`n=== SERVICIOS INICIADOS CORRECTAMENTE ===" -ForegroundColor Green
Write-Host "API Gateway:     https://localhost:7031" -ForegroundColor Cyan
Write-Host "UserService:     https://localhost:7080" -ForegroundColor Cyan  
Write-Host "ProductService:  https://localhost:7271" -ForegroundColor Cyan
Write-Host "BlazorApp:       http://localhost:5003" -ForegroundColor Cyan
Write-Host "`n=== SWAGGER/OPENAPI ===" -ForegroundColor Green
Write-Host "API Gateway Swagger: https://localhost:7031/swagger" -ForegroundColor Magenta
Write-Host "UserService Swagger: https://localhost:7080/swagger" -ForegroundColor Magenta
Write-Host "ProductService Swagger: https://localhost:7271/swagger" -ForegroundColor Magenta
Write-Host "`n=== ENDPOINTS PRINCIPALES ===" -ForegroundColor Green
Write-Host "Registro usuario: POST https://localhost:7031/users/register" -ForegroundColor Yellow
Write-Host "Login usuario:    POST https://localhost:7031/users/login" -ForegroundColor Yellow
Write-Host "Obtener productos: GET https://localhost:7031/products" -ForegroundColor Yellow
Write-Host "`n=== DATOS DE PRUEBA ===" -ForegroundColor Green
Write-Host "Admin: admin@example.com / Admin123!" -ForegroundColor White
Write-Host "User:  user@example.com / User123!" -ForegroundColor White

# Guardar información de los procesos
$processes = @{
    UserService = $userServiceProcess
    ProductService = $productServiceProcess
    ApiGateway = $apiGatewayProcess
    BlazorApp = $blazorAppProcess
}

$processes | Export-Clixml -Path ".\services-processes.xml"

Write-Host "`nPara detener todos los servicios, ejecuta: .\stop-services.ps1" -ForegroundColor Red
Write-Host "`nPresiona Ctrl+C para detener todos los servicios" -ForegroundColor Red

# Mantener el script ejecutándose
try {
    while ($true) {
        Start-Sleep -Seconds 1
    }
}
finally {
    Write-Host "`nDeteniendo todos los servicios..." -ForegroundColor Red
    Get-Content ".\services-processes.xml" -ErrorAction SilentlyContinue | ForEach-Object {
        $process = $_
        if ($process -and $process.Id) {
            Stop-Process -Id $process.Id -Force -ErrorAction SilentlyContinue
        }
    }
    Remove-Item ".\services-processes.xml" -ErrorAction SilentlyContinue
}