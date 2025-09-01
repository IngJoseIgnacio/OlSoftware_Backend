Write-Host "=== VERIFICACIÓN DE SERVICIOS ===" -ForegroundColor Green

$services = @(
    @{Name="UserService"; Url="https://localhost:5001/health"},
    @{Name="ProductService"; Url="https://localhost:5002/health"},
    @{Name="ApiGateway"; Url="https://localhost:5004/health"}
)

foreach ($service in $services) {
    try {
        $response = Invoke-WebRequest -Uri $service.Url -Method Get -SkipCertificateCheck -ErrorAction Stop
        if ($response.StatusCode -eq 200) {
            Write-Host "✅ $($service.Name): FUNCIONANDO" -ForegroundColor Green
        } else {
            Write-Host "⚠️  $($service.Name): ERROR ($($response.StatusCode))" -ForegroundColor Yellow
        }
    }
    catch {
        Write-Host "❌ $($service.Name): NO RESPONDE - $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host "`n=== URLs SWAGGER ===" -ForegroundColor Cyan
Write-Host "UserService:    https://localhost:5001/swagger" -ForegroundColor Yellow
Write-Host "ProductService: https://localhost:5002/swagger" -ForegroundColor Yellow
Write-Host "ApiGateway:     https://localhost:5004/swagger" -ForegroundColor Yellow