Write-Host "=== DETENIENDO SERVICIOS ===" -ForegroundColor Red

$ports = @(5000, 5001, 5002, 5003, 5004, 5005)

foreach ($port in $ports) {
    try {
        $connection = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
        if ($connection) {
            $process = Get-Process -Id $connection.OwningProcess -ErrorAction SilentlyContinue
            if ($process) {
                Write-Host "🛑 Deteniendo proceso en puerto $port ($($process.ProcessName))..." -ForegroundColor Yellow
                Stop-Process -Id $process.Id -Force
            }
        }
    }
    catch {
        Write-Host "⚠️  Error deteniendo puerto $port: $($_.Message)" -ForegroundColor Yellow
    }
}

Write-Host "✅ Todos los servicios detenidos" -ForegroundColor Green