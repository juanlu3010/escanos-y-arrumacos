# Compila el juego con el compilador de C# que ya trae Windows. Uso: .\compilar.ps1 [-Base]
param([switch]$Base)
$ErrorActionPreference = 'Stop'
$src = Join-Path $PSScriptRoot 'src'
$net = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$nombre = 'EscanosYArrumacos.exe'
if ($Base) { $nombre = 'EscanosYArrumacos-base.exe' }
$out = Join-Path $PSScriptRoot $nombre
$ico = Join-Path $src 'icono.ico'

$cs = Get-ChildItem $src -Filter *.cs | ForEach-Object { $_.FullName }
if ($Base) { $cs = $cs | Where-Object { $_ -notlike '*Minijuegos.cs' } }
$opt = @('/nologo', '/target:winexe', '/platform:anycpu', '/optimize+', '/codepage:65001', '/warn:3', "/out:$out",
  "/lib:$net\WPF", '/r:PresentationCore.dll', '/r:PresentationFramework.dll', '/r:WindowsBase.dll', "/r:$net\System.Xaml.dll", "/win32manifest:$src\app.manifest")
if ($Base) { $opt += '/define:BASE' }
if (Test-Path $ico) { $opt += "/win32icon:$ico"; $opt += "/resource:$ico,icono.ico" }
Get-ChildItem (Join-Path $src 'textos') -Filter *.txt | ForEach-Object { $opt += "/resource:$($_.FullName),$($_.Name)" }
& "$net\csc.exe" $opt $cs
if ($LASTEXITCODE -ne 0) { throw "La compilación ha fallado ($LASTEXITCODE)" }
Get-Item $out | Select-Object Name, Length
