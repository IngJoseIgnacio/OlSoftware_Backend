Write-Host "=== EJECUCIÓN EN UNA SOLA VENTANA ===" -ForegroundColor Green
Write-Host "⚠️  Los logs se mezclarán, recomendado solo para desarrollo" -ForegroundColor Yellow

# Ejecutar todos en segundo plano y mostrar logs combinados
$userServiceJob = Start-Job -ScriptBlock {
    cd src/UserService
    dotnet run --urls=https://localhost:5001
}

$productServiceJob = Start-Job -ScriptBlock {
    cd src/ProductService  
    dotnet run --urls=https://localhost:5002
}

$apiGatewayJob = Start-Job -ScriptBlock {
    cd src/ApiGateway
    dotnet run --urls=https://localhost:5004
}

Write-Host "`n⏳ Iniciando servicios... (Ctrl+C para detener)" -ForegroundColor Cyan

# Mostrar logs combinados
try {
    Get-Job | Receive-Job -Wait
}
catch {
    Write-Host "`n🛑 Ejecución detenida" -ForegroundColor Red
}
finally {
    # Limpiar jobs
    Get-Job | Remove-Job -Force
}