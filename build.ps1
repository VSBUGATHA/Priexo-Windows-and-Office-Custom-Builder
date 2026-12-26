param(
    [Parameter(Mandatory = $true)]
    [string]$WinIsoBuilderExe,
    [Parameter(Mandatory = $true)]
    [string]$OfficeCustomBuilderExe,
    [string]$OutputExe = ".\dist\Priexo Windows and Office Custom Builder.exe"
)

$ErrorActionPreference = "Stop"

$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path -LiteralPath $csc)) {
    throw "64-bit .NET Framework csc.exe not found at $csc"
}
if (-not (Test-Path -LiteralPath $WinIsoBuilderExe)) {
    throw "Missing PriexoCustomWinISOBuilder.exe at $WinIsoBuilderExe"
}
if (-not (Test-Path -LiteralPath $OfficeCustomBuilderExe)) {
    throw "Missing Priexo OfficeCustomBuilder.exe at $OfficeCustomBuilderExe"
}

$outDir = Split-Path -Parent $OutputExe
if ($outDir -and -not (Test-Path -LiteralPath $outDir)) {
    New-Item -ItemType Directory -Force -Path $outDir | Out-Null
}

& $csc /nologo /target:winexe /platform:x64 /optimize+ `
    "/win32manifest:.\src\app.manifest" `
    /r:System.dll,System.Drawing.dll,System.Windows.Forms.dll `
    "/resource:$WinIsoBuilderExe,PriexoCustomWinISOBuilder.exe" `
    "/resource:$OfficeCustomBuilderExe,PriexoOfficeCustomBuilder.exe" `
    "/out:$OutputExe" `
    ".\src\Program.cs"

if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE"
}

Write-Host "Built: $OutputExe"
Get-FileHash -LiteralPath $OutputExe -Algorithm SHA256
