Write-Host "=== VERIFICACIÓN DE PUERTOS ===" -ForegroundColor Green

$ports = @(5000, 5001, 5002, 5003, 5004, 5005, 5006)

foreach ($port in $ports) {
    try {
        $socket = New-Object System.Net.Sockets.TcpClient
        $socket.Connect("localhost", $port)
        $socket.Close()
        Write-Host "❌ Puerto $port está EN USO" -ForegroundColor Red
    } catch {
        Write-Host "✅ Puerto $port está DISPONIBLE" -ForegroundColor Green
    }
}

Write-Host "`n=== CONFIGURACIÓN RECOMENDADA ===" -ForegroundColor Yellow
Write-Host "UserService:    https://localhost:5001" -ForegroundColor Cyan
Write-Host "ProductService: https://localhost:5002" -ForegroundColor Cyan  
Write-Host "ApiGateway:     https://localhost:5004" -ForegroundColor Cyan
Write-Host "ApiGateway (Public): https://localhost:5000" -ForegroundColor Cyan