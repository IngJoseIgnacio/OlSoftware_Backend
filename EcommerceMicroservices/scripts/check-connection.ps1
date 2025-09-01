Write-Host "=== VERIFICANDO CONEXIÓN CON LOS MICROSERVICIOS ===" -ForegroundColor Green

$services = @(
    @{Name="ApiGateway"; Url="http://localhost:5000/health"},
    @{Name="UserService"; Url="http://localhost:5001/health"},
    @{Name="ProductService"; Url="http://localhost:5002/health"}
)

foreach ($service in $services) {
    try {
        $response = Invoke-WebRequest -Uri $service.Url -Method Get -ErrorAction Stop
        if ($response.StatusCode -eq 200) {
            Write-Host "✅ $($service.Name): CONECTADO" -ForegroundColor Green
        } else {
            Write-Host "⚠️  $($service.Name): ERROR ($($response.StatusCode))" -ForegroundColor Yellow
        }
    }
    catch {
        Write-Host "❌ $($service.Name): NO CONECTADO - $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host "`n=== INSTRUCCIONES ===`n" -ForegroundColor Cyan
Write-Host "1. Asegúrate de que SQL Server esté ejecutándose" -ForegroundColor White
Write-Host "2. Ejecuta los microservicios en este orden:" -ForegroundColor White
Write-Host "   - UserService (puerto 5001)" -ForegroundColor White
Write-Host "   - ProductService (puerto 5002)" -ForegroundColor White
Write-Host "   - ApiGateway (puerto 5000)" -ForegroundColor White
Write-Host "3. Verifica que no haya conflictos de puertos" -ForegroundColor White