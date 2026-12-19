$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'XBoost64\XBoost64.csproj'
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw '.NET 8 SDK не найден. Установите .NET 8 SDK.' }
dotnet restore $project
if ($LASTEXITCODE -ne 0) { throw 'dotnet restore завершился с ошибкой.' }
dotnet publish $project -c Release -r win-x86 --self-contained true -p:PublishSingleFile=true -p:UseAppHost=true -o (Join-Path $PSScriptRoot 'publish-x86')
if ($LASTEXITCODE -ne 0) { throw 'Сборка x86 завершилась с ошибкой.' }
dotnet publish $project -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:UseAppHost=true -o (Join-Path $PSScriptRoot 'publish-x64')
if ($LASTEXITCODE -ne 0) { throw 'Сборка x64 завершилась с ошибкой.' }
Write-Host 'Готово: publish-x86\XBOOST-64.exe и publish-x64\XBOOST-64.exe'
