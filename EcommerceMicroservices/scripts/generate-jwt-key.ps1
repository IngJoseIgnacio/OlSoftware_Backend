# Script para generar una clave JWT segura
$secretKey = [System.Convert]::ToBase64String((1..32 | ForEach-Object { [byte](Get-Random -Minimum 0 -Maximum 255) }))
Write-Host "Generated JWT Secret Key: $secretKey"
Write-Host "Length: $($secretKey.Length) characters"