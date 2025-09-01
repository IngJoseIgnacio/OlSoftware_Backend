Write-Host "=== INICIO DE MICROSERVICIOS ===" -ForegroundColor Green

# Función para iniciar un servicio
function Start-Microservice {
    param($Name, $ProjectPath, $Port, $UseHttps = $true)
    
    $protocol = if ($UseHttps) { "https" } else { "http" }
    # Usar formato de string con concatenación para evitar problemas
    $url = $protocol + "://localhost:" + $Port
    
    Write-Host "`n🚀 Iniciando $Name en $url..." -ForegroundColor Yellow
    
    $arguments = "run --project $ProjectPath --urls=$url"
    Write-Host "Ejecutando: dotnet $arguments" -ForegroundColor Gray
    
    Start-Process -FilePath "dotnet" -ArgumentList $arguments -WindowStyle Normal
    return $true
}

# Verificar que los proyectos existen
$projects = @(
    @{Name="UserService"; Path="UserService/UserService.csproj"; Port=5001},
    @{Name="ProductService"; Path="ProductService/ProductService.csproj"; Port=5002},
    @{Name="ApiGateway"; Path="ApiGateway/ApiGateway.csproj"; Port=5004}
)

foreach ($project in $projects) {
    if (-not (Test-Path $project.Path)) {
        Write-Host "❌ ERROR: No se encuentra el proyecto: $($project.Path)" -ForegroundColor Red
        exit 1
    }
}

Write-Host "✅ Todos los proyectos encontrados" -ForegroundColor Green

# 1. UserService
Start-Microservice -Name "UserService" -ProjectPath "UserService/UserService.csproj" -Port 5001

Write-Host "⏳ Esperando 10 segundos para UserService..." -ForegroundColor Gray
Start-Sleep -Seconds 10

# 2. ProductService  
Start-Microservice -Name "ProductService" -ProjectPath "ProductService/ProductService.csproj" -Port 5002

Write-Host "⏳ Esperando 10 segundos para ProductService..." -ForegroundColor Gray  
Start-Sleep -Seconds 10

# 3. ApiGateway
Start-Microservice -Name "ApiGateway" -ProjectPath "ApiGateway/ApiGateway.csproj" -Port 5004

Write-Host "⏳ Esperando 8 segundos para ApiGateway..." -ForegroundColor Gray
Start-Sleep -Seconds 8

Write-Host "`n🎉 Todos los servicios iniciados!" -ForegroundColor Green
Write-Host "`n=== URLs DE ACCESO ===" -ForegroundColor Cyan
Write-Host "UserService:    https://localhost:5001/swagger" -ForegroundColor Yellow
Write-Host "ProductService: https://localhost:5002/swagger" -ForegroundColor Yellow
Write-Host "ApiGateway:     https://localhost:5004/swagger" -ForegroundColor Yellow
Write-Host "API Pública:    https://localhost:5000/swagger" -ForegroundColor Yellow

Write-Host "`n⚠️  Asegúrate de que SQL Server esté ejecutándose" -ForegroundColor Red
Write-Host "📋 Los servicios se abrieron en ventanas separadas de consola" -ForegroundColor Magenta

# Esperar entrada para mantener la ventana abierta
Write-Host "`nPresiona cualquier tecla para cerrar esta ventana de control..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")