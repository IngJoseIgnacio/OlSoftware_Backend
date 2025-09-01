# Script para detener todos los servicios
Write-Host "Deteniendo servicios de IngresoSolution..." -ForegroundColor Red

# Detener procesos por puerto
$ports = @(5000, 5001, 5002, 5003)
foreach ($port in $ports) {
    try {
        $connections = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
        foreach ($conn in $connections) {
            if ($conn.OwningProcess -gt 0) {
                Stop-Process -Id $conn.OwningProcess -Force -ErrorAction SilentlyContinue
                Write-Host "Proceso en puerto $port detenido" -ForegroundColor Yellow
            }
        }
    } catch {
        Write-Host "Error al detener procesos en puerto $port: $($_.Message)" -ForegroundColor Red
    }
}

# Detener procesos dotnet específicos
$processNames = @("dotnet")
foreach ($procName in $processNames) {
    try {
        Get-Process $procName -ErrorAction SilentlyContinue | Where-Object {
            $_.CommandLine -like "*UserService*" -or 
            $_.CommandLine -like "*ProductService*" -or 
            $_.CommandLine -like "*ApiGateway*" -or 
            $_.CommandLine -like "*BlazorApp*"
        } | Stop-Process -Force -ErrorAction SilentlyContinue
    } catch {
        Write-Host "Error al detener procesos $procName: $($_.Message)" -ForegroundColor Red
    }
}

Write-Host "Todos los servicios han sido detenidos" -ForegroundColor Green