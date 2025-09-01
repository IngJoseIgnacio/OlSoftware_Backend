#!/bin/bash
# Script para generar una clave JWT segura
secretKey=$(head -c 32 /dev/urandom | base64)
echo "Generated JWT Secret Key: $secretKey"
echo "Length: ${#secretKey} characters"