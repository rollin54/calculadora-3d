# Genera assets/icon.ico (cuadrado redondeado con degradado violeta -> azul y "3D").
# Uso: powershell -ExecutionPolicy Bypass -File tools/make-icon.ps1
Add-Type -AssemblyName System.Drawing

$raiz = Split-Path -Parent $PSScriptRoot
$salida = Join-Path $raiz 'assets\icon.ico'
$tamanos = 16, 24, 32, 48, 64, 128, 256

function New-IconPng([int]$n) {
    $bmp = New-Object System.Drawing.Bitmap $n, $n
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'
    $g.TextRenderingHint = 'AntiAliasGridFit'
    $r = New-Object System.Drawing.RectangleF 0, 0, ($n - 1), ($n - 1)
    $rad = [Math]::Max(2, $n * 0.22)
    $d = $rad * 2
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $p.AddArc($r.X, $r.Y, $d, $d, 180, 90)
    $p.AddArc($r.Right - $d, $r.Y, $d, $d, 270, 90)
    $p.AddArc($r.Right - $d, $r.Bottom - $d, $d, $d, 0, 90)
    $p.AddArc($r.X, $r.Bottom - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    $violeta = [System.Drawing.Color]::FromArgb(124, 58, 237)
    $azul = [System.Drawing.Color]::FromArgb(59, 130, 246)
    $modo = [System.Drawing.Drawing2D.LinearGradientMode]::ForwardDiagonal
    $br = New-Object System.Drawing.Drawing2D.LinearGradientBrush -ArgumentList $r, $violeta, $azul, $modo
    $g.FillPath($br, $p)
    $f = New-Object System.Drawing.Font 'Segoe UI', ([float]($n * 0.36)), ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
    $sf = New-Object System.Drawing.StringFormat
    $sf.Alignment = 'Center'; $sf.LineAlignment = 'Center'
    $g.DrawString('3D', $f, [System.Drawing.Brushes]::White, (New-Object System.Drawing.RectangleF 0, ($n * 0.02), $n, $n), $sf)
    $g.Dispose()
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    return ,$ms.ToArray()
}

# Formato ICO con imagenes PNG
$imgs = foreach ($n in $tamanos) { ,(New-IconPng $n) }
$fs = [System.IO.File]::Create($salida)
$w = New-Object System.IO.BinaryWriter $fs
$w.Write([UInt16]0); $w.Write([UInt16]1); $w.Write([UInt16]$tamanos.Count)
$offset = 6 + 16 * $tamanos.Count
for ($i = 0; $i -lt $tamanos.Count; $i++) {
    $n = $tamanos[$i]; $b = if ($n -ge 256) { 0 } else { $n }
    $w.Write([byte]$b); $w.Write([byte]$b); $w.Write([byte]0); $w.Write([byte]0)
    $w.Write([UInt16]1); $w.Write([UInt16]32)
    $w.Write([UInt32]$imgs[$i].Length); $w.Write([UInt32]$offset)
    $offset += $imgs[$i].Length
}
foreach ($img in $imgs) { $w.Write($img) }
$w.Close()
Write-Host "Icono generado: $salida"
