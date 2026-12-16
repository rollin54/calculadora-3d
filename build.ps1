# Compila Calculadora3D.exe con el compilador de C# que ya trae Windows (.NET Framework 4.x).
# No hace falta instalar Visual Studio ni el SDK de .NET.
# Uso: powershell -ExecutionPolicy Bypass -File build.ps1
$ErrorActionPreference = 'Stop'
$raiz = $PSScriptRoot

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (-not (Test-Path $csc)) { throw 'No se encontro csc.exe (.NET Framework 4.x).' }

$dist = Join-Path $raiz 'dist'
New-Item -ItemType Directory -Force $dist | Out-Null

$icono = Join-Path $raiz 'assets\icon.ico'
if (-not (Test-Path $icono)) { & (Join-Path $raiz 'tools\make-icon.ps1') }

& $csc /nologo /codepage:65001 /target:winexe /optimize+ /nowarn:414 `
    /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll `
    "/win32icon:$icono" `
    "/out:$(Join-Path $dist 'Calculadora3D.exe')" `
    (Join-Path $raiz 'src\Calculadora3D.cs')
if ($LASTEXITCODE -ne 0) { throw "La compilacion fallo (codigo $LASTEXITCODE)." }

Write-Host "Listo: $(Join-Path $dist 'Calculadora3D.exe')"
